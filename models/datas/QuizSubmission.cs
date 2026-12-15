namespace Online_Quiz_and_Assessment_System_Backend.Models.Datas;

public sealed class QuizSubmission
{
    public int Id { get; set; }
    public int AttemptId { get; init; }
    public DateTime SubmittedAtUtc { get; init; }
    public int TotalScore { get; init; }
    public int MaxScore { get; init; }
    public List<QuizSubmissionQuestionScore> QuestionScores { get; init; } = [];
}
