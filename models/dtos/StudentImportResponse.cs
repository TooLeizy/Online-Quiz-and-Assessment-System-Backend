namespace Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

public sealed record StudentImportResponse(int AddedCount, int SkippedCount, int ErrorCount, IReadOnlyList<StudentImportRowResult> Rows);
