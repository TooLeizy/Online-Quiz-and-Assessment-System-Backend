using Microsoft.EntityFrameworkCore;
using Online_Quiz_and_Assessment_System_Backend.Database;
using Online_Quiz_and_Assessment_System_Backend.Models.Datas;
using Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

namespace Online_Quiz_and_Assessment_System_Backend.Repositories;

public sealed class QuestionRepository(QuizDbContext database)
{
    private IQueryable<Question> Owned(int ownerId) =>
        database.Questions.Where(question => question.OwnerTeacherId == ownerId);

    public Task<Question?> FindAsync(int ownerId, int id, CancellationToken ct) =>
        Owned(ownerId).AsNoTracking().Include(question => question.Options)
            .SingleOrDefaultAsync(question => question.Id == id, ct);

    public async Task<Question?> ReplaceAsync(int ownerId, int id, Question replacement, CancellationToken ct)
    {
        await using var transaction = await database.Database.BeginTransactionAsync(ct);
        var updated = await Owned(ownerId).Where(question => question.Id == id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(question => question.Type, replacement.Type)
                .SetProperty(question => question.Text, replacement.Text)
                .SetProperty(question => question.TopicId, replacement.TopicId), ct);
        if (updated == 0)
            return null;

        var options = database.Set<QuestionOption>();
        await options.Where(option => option.QuestionId == id).ExecuteDeleteAsync(ct);
        foreach (var option in replacement.Options)
            option.QuestionId = id;
        options.AddRange(replacement.Options);
        await database.SaveChangesAsync(ct);

        var saved = await FindAsync(ownerId, id, ct);
        await transaction.CommitAsync(ct);
        return saved;
    }

    public async Task CreateAsync(Question question, CancellationToken ct)
    {
        database.Questions.Add(question);
        await database.SaveChangesAsync(ct);
    }

    public async Task<PagedResponse<QuestionSummary>> ListAsync(int ownerId, int page, int pageSize,
        string? keyword, int? topicId, CancellationToken ct)
    {
        var query = Owned(ownerId).AsNoTracking();
        if (!string.IsNullOrEmpty(keyword))
            query = query.Where(question => question.Text.Contains(keyword));
        if (topicId.HasValue)
            query = query.Where(question => question.TopicId == topicId.Value);
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(question => question.Id).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(question => new QuestionSummary(question.Id, question.Type, question.Text, question.TopicId)).ToListAsync(ct);
        return new(items, page, pageSize, total);
    }

    public Task<int> CountOwnedAsync(int ownerId, IReadOnlyList<int> ids, CancellationToken ct) =>
        database.Questions.CountAsync(question => question.OwnerTeacherId == ownerId && ids.Contains(question.Id), ct);
}
