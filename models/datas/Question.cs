namespace Online_Quiz_and_Assessment_System_Backend.Models.Datas;

public sealed class Question
{
    public int Id { get; set; }
    public int OwnerTeacherId { get; init; }
    public required string Type { get; init; }
    public required string Text { get; init; }
    public int? TopicId { get; init; }
    public DateTime CreatedAt { get; set; }
    public List<QuestionOption> Options { get; init; } = [];
}
