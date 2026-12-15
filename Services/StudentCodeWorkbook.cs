using System.Globalization;
using System.IO.Compression;
using System.Xml;
using System.Xml.Linq;

namespace Online_Quiz_and_Assessment_System_Backend.Services;

internal static class StudentCodeWorkbook
{
    private const int MaxDataRows = 500;
    private const int MaxXmlBytes = 8 * 1024 * 1024;

    public static List<(int RowNumber, string? Code)> Read(Stream stream, CancellationToken ct)
    {
        using var archive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true);
        var workbook = ReadPart(archive, "xl/workbook.xml");
        var relationships = ReadPart(archive, "xl/_rels/workbook.xml.rels");
        var first = workbook.Element(workbook.Name.Namespace + "sheets")?.Elements().FirstOrDefault();
        var relationshipId = first?.Attributes().FirstOrDefault(attribute => attribute.Name.LocalName == "id")?.Value;
        var sheet = relationships.Elements().FirstOrDefault(item => (string?)item.Attribute("Id") == relationshipId);
        if (relationshipId is null || sheet is null || !HasType(sheet, "worksheet"))
            throw InvalidFile("Tệp phải có một trang tính đầu tiên hợp lệ.");

        var shared = relationships.Elements().FirstOrDefault(item => HasType(item, "sharedStrings"));
        var strings = shared is null ? [] : ReadPart(archive, PartPath(shared)).Elements()
            .Select(ReadRichText).ToArray();
        var worksheet = ReadPart(archive, PartPath(sheet));
        var ns = worksheet.Name.Namespace;
        var rows = worksheet.Element(ns + "sheetData")?.Elements(ns + "row").ToList() ?? [];
        if (rows.Count == 0 || (string?)rows[0].Attribute("r") is not (null or "1"))
            throw InvalidFile("Dòng đầu phải chứa cột studentCode.");

        var header = rows[0].Elements(ns + "c")
            .Where(cell => string.Equals(CellText(cell, strings)?.Trim(), "studentCode", StringComparison.OrdinalIgnoreCase))
            .ToList();
        var column = header.Count == 1 ? Column(header[0]) : "";
        if (column.Length == 0)
            throw InvalidFile("Dòng đầu phải chứa đúng một cột studentCode.");

        var result = new List<(int RowNumber, string? Code)>();
        var previous = 1;
        foreach (var row in rows.Skip(1))
        {
            ct.ThrowIfCancellationRequested();
            var reference = (string?)row.Attribute("r");
            var number = reference is null ? previous + 1
                : int.TryParse(reference, NumberStyles.None, CultureInfo.InvariantCulture, out var parsed) ? parsed : 0;
            if (number <= previous || number > MaxDataRows + 1)
                throw InvalidFile("Tệp phải có tối đa 500 dòng dữ liệu theo thứ tự.");

            for (var missing = previous + 1; missing < number; missing++)
                result.Add((missing, null));

            var cell = row.Elements(ns + "c").FirstOrDefault(item => Column(item) == column);
            result.Add((number, cell is null ? null : CellText(cell, strings)?.Trim()));
            previous = number;
        }
        return result;
    }

    private static XElement ReadPart(ZipArchive archive, string path)
    {
        var part = archive.GetEntry(path);
        if (part is null || part.Length > MaxXmlBytes)
            throw InvalidFile("Cấu trúc tệp Excel không hợp lệ hoặc vượt giới hạn.");

        using var input = part.Open();
        using var reader = XmlReader.Create(input, new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            MaxCharactersInDocument = MaxXmlBytes
        });
        return XElement.Load(reader);
    }

    private static bool HasType(XElement relationship, string kind) =>
        ((string?)relationship.Attribute("Type"))?.EndsWith("/" + kind, StringComparison.Ordinal) == true;

    private static string PartPath(XElement relationship)
    {
        var target = (string?)relationship.Attribute("Target");
        var package = new Uri("https://workbook.invalid/xl/workbook.xml");
        if (string.IsNullOrEmpty(target) || (string?)relationship.Attribute("TargetMode") == "External"
            || !Uri.TryCreate(package, target, out var uri) || uri.Host != package.Host
            || uri.Scheme != package.Scheme || !string.IsNullOrEmpty(uri.Query) || !string.IsNullOrEmpty(uri.Fragment))
            throw InvalidFile("Đường dẫn thành phần trong tệp Excel không hợp lệ.");

        return Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/'));
    }

    private static string Column(XElement cell) =>
        new(((string?)cell.Attribute("r") ?? "").TakeWhile(char.IsAsciiLetter).ToArray());

    private static string ReadRichText(XElement item) =>
        string.Concat(item.Elements().Where(part => part.Name.LocalName is "t" or "r")
            .SelectMany(part => part.Name.LocalName == "t" ? [part] : part.Elements(part.Name.Namespace + "t"))
            .Select(part => part.Value));

    private static string? CellText(XElement cell, string[] strings)
    {
        var ns = cell.Name.Namespace;
        var value = cell.Element(ns + "v")?.Value;
        return (string?)cell.Attribute("t") switch
        {
            "s" => int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var index)
                && index >= 0 && index < strings.Length ? strings[index] : throw InvalidFile("Tham chiếu chuỗi trong tệp không hợp lệ."),
            "inlineStr" => cell.Element(ns + "is") is XElement inline ? ReadRichText(inline) : null,
            "e" or "b" => null,
            _ => value
        };
    }

    private static RequestValidationException InvalidFile(string message) => new("file", message);
}
