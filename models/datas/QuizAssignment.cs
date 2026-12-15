namespace Online_Quiz_and_Assessment_System_Backend.Models.Datas;

public sealed class QuizAssignment
{
    public int Id { get; set; }
    public int QuizId { get; init; }
    public int ClassId { get; init; }
    public int OwnerTeacherId { get; init; }
    public required string Title { get; init; }
    public int TimeLimitMinutes { get; init; }
    public DateTime SubmissionDeadlineUtc { get; init; }
    public DateTime PublishedAtUtc { get; set; }
    public DateTime? ScoresReleasedAtUtc { get; set; }
    public List<QuizAssignmentStudent> Students { get; init; } = [];
    public List<AssignmentQuestion> Questions { get; init; } = [];
}
