namespace Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

public sealed record RefreshResponse(string AccessToken, int ExpiresIn, string Role);
