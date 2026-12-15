namespace Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

public sealed record QuestionResponse(int Id, string Type, string Text, IReadOnlyList<OptionResponse> Options, int? TopicId = null);
