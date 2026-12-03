namespace Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

public sealed record StudentQuestionResponse(int Id, string Type, string Text, IReadOnlyList<StudentOptionResponse> Options, IReadOnlyList<int> OptionIds);
