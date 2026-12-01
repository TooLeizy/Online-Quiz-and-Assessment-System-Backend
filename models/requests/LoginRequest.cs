using System.ComponentModel.DataAnnotations;

namespace Online_Quiz_and_Assessment_System_Backend.Models.Requests;

public sealed record LoginRequest(
    [Required, MaxLength(100)] string Username,
    [Required, MaxLength(72)] string Password);
