namespace Online_Quiz_and_Assessment_System_Backend.Models.Datas;

public sealed class Quiz
{
    public const string Draft = "Draft";

    public int Id { get; set; }
    public int OwnerTeacherId { get; init; }
    public required string Title { get; set; }
    public string Status { get; init; } = Draft;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<QuizQuestion> Questions { get; init; } = [];
}
