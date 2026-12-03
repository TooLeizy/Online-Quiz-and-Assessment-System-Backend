namespace Online_Quiz_and_Assessment_System_Backend.Models.Datas;

public sealed class AssignmentQuestion
{
    public int Id { get; set; }
    public int AssignmentId { get; init; }
    public int Position { get; init; }
    public required string Type { get; init; }
    public required string Text { get; init; }
    public int Points { get; init; } = 1;
    public List<AssignmentOption> Options { get; init; } = [];
}
