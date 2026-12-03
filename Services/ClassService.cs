using Online_Quiz_and_Assessment_System_Backend.Models.Datas;
using Online_Quiz_and_Assessment_System_Backend.Models.Dtos;
using Online_Quiz_and_Assessment_System_Backend.Models.Requests;
using Online_Quiz_and_Assessment_System_Backend.Repositories;

namespace Online_Quiz_and_Assessment_System_Backend.Services;

public sealed class ClassService(ClassRepository classes, UserRepository users)
{
    public Task<ClassResponse> CreateAsync(int ownerId, CreateClassRequest request, CancellationToken ct)
    {
        var name = request.Name?.Trim();
        if (string.IsNullOrEmpty(name))
            throw new RequestValidationException("name", "Class name is required");
        if (name.Length > 150)
            throw new RequestValidationException("name", "Class name cannot exceed 150 characters.");

        return classes.CreateAsync(new Class { OwnerTeacherId = ownerId, Name = name }, ct);
    }

    public Task<List<ClassResponse>> ListAsync(int ownerId, CancellationToken ct) => classes.ListAsync(ownerId, ct);

    public async Task<List<ClassStudentResponse>?> ListStudentsAsync(int ownerId, int classId, CancellationToken ct) =>
        await classes.ExistsAsync(ownerId, classId, ct) ? await classes.ListStudentsAsync(classId, ct) : null;

    public async Task<ClassStudentResponse?> AddStudentAsync(int ownerId, int classId, AddClassStudentRequest request,
        CancellationToken ct)
    {
        if (!await classes.ExistsAsync(ownerId, classId, ct))
            return null;

        var code = request.StudentCode?.Trim();
        if (string.IsNullOrEmpty(code))
            throw new RequestValidationException("studentCode", "Student ID is required.");

        var matches = code.Length <= 50 ? await users.FindStudentsByCodeAsync(code, ct) : [];
        if (matches.Count == 0)
            throw new RequestValidationException("studentCode", "Student ID does not match an existing student.");
        if (matches.Count > 1)
            throw new RequestConflictException("Student ID matches multiple accounts.");

        var student = matches[0];

        if (!await classes.TryAddStudentAsync(classId, student.Id, ct))
            throw new RequestConflictException("This student is already in the class");

        return new(student.FullName!, student.PersonCode!);
    }
}
