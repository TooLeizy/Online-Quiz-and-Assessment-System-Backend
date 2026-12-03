namespace Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

public sealed record StudentAttemptResponse(int Id, int AssignmentId, string Title, DateTime ExpiresAtUtc, DateTime ServerTimeUtc, string Status, IReadOnlyList<StudentQuestionResponse> Questions);
