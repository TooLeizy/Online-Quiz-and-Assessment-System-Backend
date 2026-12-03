using Microsoft.EntityFrameworkCore;
using Online_Quiz_and_Assessment_System_Backend.Database;
using Online_Quiz_and_Assessment_System_Backend.Models.Datas;
using Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

namespace Online_Quiz_and_Assessment_System_Backend.Repositories;

public sealed class QuizRepository(QuizDbContext database)
{
    private IQueryable<Quiz> Drafts(int ownerId) =>
        database.Quizzes.Where(quiz => quiz.OwnerTeacherId == ownerId && quiz.Status == Quiz.Draft);

    public Task<Quiz?> FindAsync(int ownerId, int id, CancellationToken ct) =>
        Drafts(ownerId).AsNoTracking()
            .Include(quiz => quiz.Questions).ThenInclude(item => item.Question).ThenInclude(question => question.Options)
            .SingleOrDefaultAsync(quiz => quiz.Id == id, ct);

    public Task<bool> ExistsAsync(int ownerId, int id, CancellationToken ct) =>
        Drafts(ownerId).AnyAsync(quiz => quiz.Id == id, ct);

    public Task<int> SaveSettingsAsync(int ownerId, int id, int minutes, DateTime deadlineUtc, CancellationToken ct) =>
        Drafts(ownerId).Where(quiz => quiz.Id == id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(quiz => quiz.TimeLimitMinutes, minutes)
                .SetProperty(quiz => quiz.SubmissionDeadlineUtc, deadlineUtc)
                .SetProperty(quiz => quiz.UpdatedAt, quiz => DateTime.UtcNow), ct);

    public async Task<PagedResponse<QuizSummary>> ListAsync(int ownerId, int page, int pageSize, CancellationToken ct)
    {
        var query = Drafts(ownerId).AsNoTracking();
        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(quiz => quiz.UpdatedAt).ThenByDescending(quiz => quiz.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(quiz => new QuizSummary(quiz.Id, quiz.Title, quiz.Status, quiz.UpdatedAt)).ToListAsync(ct);
        return new(items.Select(item => item with { UpdatedAt = DateTime.SpecifyKind(item.UpdatedAt, DateTimeKind.Utc) })
            .ToList(), page, pageSize, total);
    }

    public async Task<Quiz> CreateAsync(Quiz quiz, CancellationToken ct)
    {
        database.Quizzes.Add(quiz);
        await database.SaveChangesAsync(ct);
        return (await FindAsync(quiz.OwnerTeacherId, quiz.Id, ct))!;
    }

    public async Task<Quiz?> ReplaceAsync(int ownerId, int id, string title, List<QuizQuestion> items, CancellationToken ct)
    {
        await using var transaction = await database.Database.BeginTransactionAsync(ct);
        // Update the parent first so simultaneous replacements serialize on the same quiz.
        var updated = await Drafts(ownerId).Where(quiz => quiz.Id == id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(quiz => quiz.Title, title)
                .SetProperty(quiz => quiz.UpdatedAt, quiz => DateTime.UtcNow), ct);
        if (updated == 0)
        {
            return null;
        }

        await database.QuizQuestions.Where(item => item.QuizId == id).ExecuteDeleteAsync(ct);
        foreach (var item in items)
        {
            item.QuizId = id;
        }

        database.QuizQuestions.AddRange(items);
        await database.SaveChangesAsync(ct);
        var quiz = await FindAsync(ownerId, id, ct);
        await transaction.CommitAsync(ct);
        return quiz;
    }
}
