namespace Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

public sealed record StudentAssignmentResponse(int Id, string Title, DateTime SubmissionDeadlineUtc, string Status);
