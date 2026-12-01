namespace Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

public sealed record PagedResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalItems);
