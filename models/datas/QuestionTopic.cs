namespace Online_Quiz_and_Assessment_System_Backend.Models.Datas;

public sealed class QuestionTopic
{
    public int Id { get; set; }
    public int OwnerTeacherId { get; init; }
    public required string Name { get; init; }
}
