namespace Online_Quiz_and_Assessment_System_Backend.Models.Datas;

public sealed class AttemptAnswerOption
{
    public int AttemptId { get; init; }
    public int AssignmentId { get; init; }
    public int AssignmentQuestionId { get; init; }
    public int AssignmentOptionId { get; init; }
}
