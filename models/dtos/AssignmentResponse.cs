namespace Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

public sealed record AssignmentResponse(int Id, int QuizId, int ClassId, string Title, DateTime SubmissionDeadlineUtc, int RecipientCount);
