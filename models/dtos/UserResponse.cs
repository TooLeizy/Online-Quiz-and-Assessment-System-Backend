namespace Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

public sealed record UserResponse(int Id, string Username, string Role, string? PersonCode, string? FullName, string? Gender);
