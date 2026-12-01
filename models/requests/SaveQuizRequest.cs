using System.ComponentModel.DataAnnotations;

namespace Online_Quiz_and_Assessment_System_Backend.Models.Requests;

public sealed record SaveQuizRequest(
    [Required, MaxLength(250)] string Title,
    [Required] IReadOnlyList<int> QuestionIds);
