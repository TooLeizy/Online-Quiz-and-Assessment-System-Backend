namespace Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

public sealed record StudentImportRowResult(int RowNumber, string? StudentCode, string Status, string? Message);
