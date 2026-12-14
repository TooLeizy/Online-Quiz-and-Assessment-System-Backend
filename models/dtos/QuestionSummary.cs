namespace Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

public sealed record QuestionSummary(int Id, string Type, string Text, int? TopicId = null);
