namespace Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

public sealed record TeacherAssignmentSummary(
    int AssignmentId,
    int QuizId,
    string Title,
    int ClassId,
    string ClassName,
    DateTime PublishedAtUtc,
    DateTime SubmissionDeadlineUtc,
    DateTime? ScoresReleasedAtUtc);
