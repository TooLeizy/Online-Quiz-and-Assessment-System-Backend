namespace Online_Quiz_and_Assessment_System_Backend.Models.Datas;

public sealed class User
{
    public int Id { get; set; }
    public required string Username { get; init; }
    public required string PasswordHash { get; init; }
    public required string Role { get; init; }
    public string? PersonCode { get; init; }
    public string? FullName { get; init; }
    public string? Gender { get; init; }
    public DateTime CreatedAt { get; set; }
}
