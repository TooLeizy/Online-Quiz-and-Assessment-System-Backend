using Microsoft.EntityFrameworkCore;
using Online_Quiz_and_Assessment_System_Backend.Database;
using Online_Quiz_and_Assessment_System_Backend.Models.Datas;
using Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

namespace Online_Quiz_and_Assessment_System_Backend.Repositories;

public sealed class ResultsRepository(QuizDbContext database)
{
    private IQueryable<QuizAssignment> Owned(int assignmentId, int teacherId) =>
        database.QuizAssignments.Where(item => item.Id == assignmentId && item.OwnerTeacherId == teacherId);

    public async Task<(List<AssignmentQuestion> Questions, List<AnalyticsSubmission> Submissions)?>
        GetAnalyticsDataAsync(int assignmentId, int teacherId, CancellationToken ct)
    {
        if (!await Owned(assignmentId, teacherId).AnyAsync(ct))
            return null;

        var questions = await database.AssignmentQuestions.AsNoTracking()
            .Where(question => question.AssignmentId == assignmentId).OrderBy(question => question.Position).ToListAsync(ct);
        // Read each total together with its correct answers so a new submission cannot affect only one metric.
        var submissions = await (from attempt in database.QuizAttempts
                                 join submission in database.QuizSubmissions on attempt.Id equals submission.AttemptId
                                 where attempt.AssignmentId == assignmentId
                                 select new AnalyticsSubmission(submission.TotalScore, submission.QuestionScores
                                     .Where(score => score.AwardedPoints > 0)
                                     .Select(score => score.AssignmentQuestionId).ToList())).ToListAsync(ct);
        return (questions, submissions);
    }

    public async Task<TeacherResultsResponse?> GetTeacherResultsAsync(int assignmentId, int teacherId, CancellationToken ct)
    {
        var result = await Owned(assignmentId, teacherId).Select(assignment => new
        {
            assignment.Id,
            assignment.ScoresReleasedAtUtc,
            Students = (from recipient in assignment.Students
                        join user in database.Users on recipient.StudentUserId equals user.Id
                        join attempt in database.QuizAttempts.Where(item => item.AssignmentId == assignmentId)
                            on user.Id equals attempt.StudentUserId into attempts
                        from attempt in attempts.DefaultIfEmpty()
                        orderby user.FullName, user.Id
                        select new TeacherStudentResult(user.Id, user.FullName ?? user.Username,
                            attempt != null && attempt.Submission != null ? (int?)attempt.Submission.TotalScore : null,
                            attempt != null && attempt.Submission != null ? (int?)attempt.Submission.MaxScore : null))
                .ToList()
        }).SingleOrDefaultAsync(ct);

        return result is null ? null : new(result.Id,
            result.ScoresReleasedAtUtc is DateTime released ? DateTime.SpecifyKind(released, DateTimeKind.Utc) : null,
            result.Students.Count(item => item.Score.HasValue), result.Students.Count, result.Students);
    }

    public async Task<ReleaseResultsResponse?> ReleaseAsync(int assignmentId, int teacherId, CancellationToken ct)
    {
        var owned = Owned(assignmentId, teacherId);
        await owned.Where(item => item.ScoresReleasedAtUtc == null)
            .ExecuteUpdateAsync(setters => setters.SetProperty(item => item.ScoresReleasedAtUtc, item => DateTime.UtcNow), ct);

        var released = await owned.Select(item => item.ScoresReleasedAtUtc).SingleOrDefaultAsync(ct);
        return released.HasValue ? new(DateTime.SpecifyKind(released.Value, DateTimeKind.Utc)) : null;
    }

    public Task<StudentResultResponse?> GetStudentResultAsync(int assignmentId, int studentId, CancellationToken ct) =>
        (from assignment in database.QuizAssignments
         where assignment.Id == assignmentId && assignment.Students.Any(item => item.StudentUserId == studentId)
         join attempt in database.QuizAttempts.Where(item => item.StudentUserId == studentId)
             on assignment.Id equals attempt.AssignmentId into attempts
         from attempt in attempts.DefaultIfEmpty()
         let submission = attempt.Submission
         select new StudentResultResponse(
             submission == null ? "NotSubmitted" : assignment.ScoresReleasedAtUtc == null ? "PendingRelease" : "Released",
             submission != null && assignment.ScoresReleasedAtUtc != null ? (int?)submission.TotalScore : null,
             submission != null && assignment.ScoresReleasedAtUtc != null ? (int?)submission.MaxScore : null))
        .SingleOrDefaultAsync(ct);
}
