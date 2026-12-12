using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Online_Quiz_and_Assessment_System_Backend.Database;
using Online_Quiz_and_Assessment_System_Backend.Models.Datas;

namespace Online_Quiz_and_Assessment_System_Backend.Repositories;

public sealed class AttemptRepository(QuizDbContext database)
{
    private IQueryable<QuizAttempt> ForStudent(int assignmentId, int studentId) =>
        database.QuizAttempts.Where(attempt => attempt.AssignmentId == assignmentId && attempt.StudentUserId == studentId);

    public Task<QuizAttempt?> FindAsync(int assignmentId, int studentId, CancellationToken ct) =>
        ForStudent(assignmentId, studentId).AsNoTracking().SingleOrDefaultAsync(ct);

    public Task<QuizAttempt?> FindWithAnswersAsync(int assignmentId, int studentId, CancellationToken ct) =>
        ForStudent(assignmentId, studentId).AsNoTracking().Include(attempt => attempt.Submission).Include(attempt => attempt.Answers)
            .SingleOrDefaultAsync(ct);

    public async Task CreateAsync(QuizAttempt attempt, CancellationToken ct)
    {
        database.QuizAttempts.Add(attempt);
        try
        {
            await database.SaveChangesAsync(ct);
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 2601 or 2627 })
        {
            // A simultaneous request may already have created the single permitted attempt.
            database.Entry(attempt).State = EntityState.Detached;
        }
    }

    public async Task<(QuizSubmission? Submission, bool Expired)> SubmitAsync(int assignmentId, int studentId,
        Func<QuizAttempt, IReadOnlyList<AssignmentQuestion>, DateTime, QuizSubmission> grade, CancellationToken ct)
    {
        await using var transaction = await database.Database.BeginTransactionAsync(ct);
        var owned = ForStudent(assignmentId, studentId);
        if (await LockAsync(owned, ct) == 0)
            return (null, false);

        var attempt = await owned.AsNoTracking().Include(item => item.Submission).Include(item => item.Answers)
            .SingleAsync(ct);
        if (attempt.Submission is not null)
            return (attempt.Submission, false);

        var now = DateTime.UtcNow;
        if (attempt.ExpiresAtUtc <= now)
            return (null, true);

        var questions = await database.AssignmentQuestions.AsNoTracking().Where(item => item.AssignmentId == assignmentId)
            .Include(item => item.Options).ToListAsync(ct);
        var submission = grade(attempt, questions, now);
        database.QuizSubmissions.Add(submission);
        await database.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return (submission, false);
    }

    // Both answer replacement and submission acquire the same write lock before reading selections.
    private static Task<int> LockAsync(IQueryable<QuizAttempt> query, CancellationToken ct) =>
        query.ExecuteUpdateAsync(setters => setters.SetProperty(item => item.ExpiresAtUtc, item => item.ExpiresAtUtc), ct);

    public async Task<bool> ReplaceAnswerAsync(int assignmentId, int studentId, int attemptId, int questionId,
        IReadOnlyList<int> optionIds, CancellationToken ct)
    {
        await using var transaction = await database.Database.BeginTransactionAsync(ct);
        var locked = await LockAsync(ForStudent(assignmentId, studentId).Where(attempt => attempt.Id == attemptId), ct);
        if (locked == 0 || !await database.QuizAttempts.AnyAsync(attempt => attempt.Id == attemptId
            && attempt.ExpiresAtUtc > DateTime.UtcNow && attempt.Submission == null, ct))
            return false;

        await database.AttemptAnswerOptions
            .Where(answer => answer.AttemptId == attemptId && answer.AssignmentQuestionId == questionId)
            .ExecuteDeleteAsync(ct);
        database.AttemptAnswerOptions.AddRange(optionIds.Select(optionId => new AttemptAnswerOption
        {
            AttemptId = attemptId,
            AssignmentId = assignmentId,
            AssignmentQuestionId = questionId,
            AssignmentOptionId = optionId
        }));
        await database.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return true;
    }
}
