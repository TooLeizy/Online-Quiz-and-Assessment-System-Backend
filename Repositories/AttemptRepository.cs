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
        ForStudent(assignmentId, studentId).AsNoTracking().Include(attempt => attempt.Answers)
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

    public async Task<bool> ReplaceAnswerAsync(int assignmentId, int studentId, int attemptId, int questionId,
        IReadOnlyList<int> optionIds, CancellationToken ct)
    {
        await using var transaction = await database.Database.BeginTransactionAsync(ct);
        // Lock the attempt while replacing its selections and evaluate expiry at write time.
        var writable = await ForStudent(assignmentId, studentId)
            .Where(attempt => attempt.Id == attemptId && attempt.ExpiresAtUtc > DateTime.UtcNow)
            .ExecuteUpdateAsync(setters => setters.SetProperty(attempt => attempt.ExpiresAtUtc,
                attempt => attempt.ExpiresAtUtc), ct);
        if (writable == 0)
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
