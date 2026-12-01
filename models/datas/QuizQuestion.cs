namespace Online_Quiz_and_Assessment_System_Backend.Models.Datas;

public sealed class QuizQuestion
{
    public int QuizId { get; set; }
    public int QuestionId { get; init; }
    public int Position { get; init; }
    public Question Question { get; set; } = null!;
}
