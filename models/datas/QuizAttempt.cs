namespace Online_Quiz_and_Assessment_System_Backend.Models.Datas;

public sealed class QuizAttempt
{
    public int Id { get; set; }
    public int AssignmentId { get; init; }
    public int StudentUserId { get; init; }
    public DateTime StartedAtUtc { get; init; }
    public DateTime ExpiresAtUtc { get; init; }
    public List<AttemptAnswerOption> Answers { get; init; } = [];
    public QuizSubmission? Submission { get; set; }
}
