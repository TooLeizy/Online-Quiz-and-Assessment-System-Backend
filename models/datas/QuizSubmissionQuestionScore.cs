namespace Online_Quiz_and_Assessment_System_Backend.Models.Datas;

public sealed class QuizSubmissionQuestionScore
{
    public int SubmissionId { get; set; }
    public int AssignmentQuestionId { get; init; }
    public int AwardedPoints { get; init; }
}
