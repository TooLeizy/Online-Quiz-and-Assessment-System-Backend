namespace Online_Quiz_and_Assessment_System_Backend.Models.Datas;

public sealed class Class
{
    public int Id { get; set; }
    public int OwnerTeacherId { get; init; }
    public required string Name { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public List<ClassMember> Members { get; init; } = [];
}
