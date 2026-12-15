using System.Xml;
using Online_Quiz_and_Assessment_System_Backend.Models.Dtos;
using Online_Quiz_and_Assessment_System_Backend.Repositories;

namespace Online_Quiz_and_Assessment_System_Backend.Services;

public sealed class StudentImportService(ClassRepository classes, UserRepository users)
{
    public const long MaxFileBytes = 5 * 1024 * 1024;

    public async Task<StudentImportResponse?> ImportAsync(int ownerId, int classId, IFormFile? file, CancellationToken ct)
    {
        if (!await classes.ExistsAsync(ownerId, classId, ct))
            return null;

        if (file is null || file.Length == 0 || file.Length > MaxFileBytes
            || !string.Equals(Path.GetExtension(file.FileName), ".xlsx", StringComparison.OrdinalIgnoreCase))
            throw new RequestValidationException("file", "Hãy chọn tệp .xlsx có dung lượng tối đa 5 MB.");

        List<(int RowNumber, string? Code)> entries;
        try
        {
            using var workbook = new MemoryStream((int)file.Length);
            await file.CopyToAsync(workbook, ct);
            workbook.Position = 0;
            entries = StudentCodeWorkbook.Read(workbook, ct);
        }
        catch (Exception error) when (error is InvalidDataException or XmlException or IOException)
        {
            throw new RequestValidationException("file", "Tệp .xlsx bị hỏng hoặc không đúng định dạng.");
        }

        var enrolled = (await classes.GetStudentIdsAsync(classId, ct)).ToHashSet();
        var rows = new List<StudentImportRowResult>(entries.Count);
        foreach (var (rowNumber, code) in entries)
        {
            ct.ThrowIfCancellationRequested();
            if (string.IsNullOrEmpty(code))
            {
                rows.Add(new(rowNumber, code, "Error", "Mã học sinh bị trống."));
                continue;
            }

            var matches = code.Length <= 50 ? await users.FindStudentsByCodeAsync(code, ct) : [];
            if (matches.Count != 1)
            {
                rows.Add(new(rowNumber, code, "Error", matches.Count == 0
                    ? "Không tìm thấy học sinh." : "Mã khớp nhiều tài khoản học sinh."));
                continue;
            }

            var studentId = matches[0].Id;
            if (!enrolled.Add(studentId) || !await classes.TryAddStudentAsync(classId, studentId, ct))
                rows.Add(new(rowNumber, code, "Skipped", "Học sinh đã có trong lớp hoặc lặp trong tệp."));
            else
                rows.Add(new(rowNumber, code, "Added", null));
        }

        return new(rows.Count(row => row.Status == "Added"), rows.Count(row => row.Status == "Skipped"),
            rows.Count(row => row.Status == "Error"), rows);
    }
}
