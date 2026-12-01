namespace Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

public sealed record LoginResponse(string AccessToken, int ExpiresIn, string Role, string RefreshToken, int RefreshExpiresIn);
