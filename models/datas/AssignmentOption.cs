namespace Online_Quiz_and_Assessment_System_Backend.Models.Datas;

public sealed class AssignmentOption
{
    public int Id { get; set; }
    public int AssignmentQuestionId { get; init; }
    public int Position { get; init; }
    public required string Text { get; init; }
    public bool IsCorrect { get; init; }
}
