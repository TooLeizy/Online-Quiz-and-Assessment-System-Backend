using System.ComponentModel.DataAnnotations;

namespace Online_Quiz_and_Assessment_System_Backend.Models.Requests;

public sealed record RefreshRequest([Required, MaxLength(4096)] string RefreshToken);
