namespace Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

public sealed record QuizResponse(int Id, string Title, string Status, IReadOnlyList<QuestionResponse> Questions,
    int? TimeLimitMinutes, DateTime? SubmissionDeadlineUtc);
