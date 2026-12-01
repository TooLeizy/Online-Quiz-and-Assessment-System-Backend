namespace Online_Quiz_and_Assessment_System_Backend.Models.Datas;

public sealed class QuestionOption
{
    public int Id { get; set; }
    public int QuestionId { get; set; }
    public required string Text { get; init; }
    public int Position { get; init; }
    public bool IsCorrect { get; init; }
}
