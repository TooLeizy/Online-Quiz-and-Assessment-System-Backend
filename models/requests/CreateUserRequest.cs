using System.ComponentModel.DataAnnotations;

namespace Online_Quiz_and_Assessment_System_Backend.Models.Requests;

public sealed record CreateUserRequest(
    [Required, MaxLength(100)] string Username,
    [Required, MaxLength(72)] string Password,
    [Required] string Role,
    [Required, MaxLength(50)] string PersonCode,
    [Required, MaxLength(150)] string FullName,
    [Required, MaxLength(20)] string Gender);
