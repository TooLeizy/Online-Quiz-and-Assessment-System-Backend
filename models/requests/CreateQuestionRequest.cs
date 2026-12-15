using System.ComponentModel.DataAnnotations;

namespace Online_Quiz_and_Assessment_System_Backend.Models.Requests;

public sealed record CreateQuestionRequest(
    [Required] string Type,
    [Required] string Text,
    [Required] IReadOnlyList<QuestionOptionRequest?> Options,
    int? TopicId = null);
