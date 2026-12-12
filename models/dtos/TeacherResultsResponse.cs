namespace Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

public sealed record TeacherResultsResponse(int AssignmentId, DateTime? ScoresReleasedAtUtc, int SubmittedCount, int AssignedCount, IReadOnlyList<TeacherStudentResult> Students);
