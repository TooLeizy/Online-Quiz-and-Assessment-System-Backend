using Microsoft.EntityFrameworkCore;
using Online_Quiz_and_Assessment_System_Backend.Database;
using Online_Quiz_and_Assessment_System_Backend.Models.Datas;
using Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

namespace Online_Quiz_and_Assessment_System_Backend.Repositories;

public sealed class QuestionRepository(QuizDbContext database)
{
    public async Task CreateAsync(Question question, CancellationToken ct)
    {
        database.Questions.Add(question);
        await database.SaveChangesAsync(ct);
    }

    public async Task<PagedResponse<QuestionSummary>> ListAsync(int ownerId, int page, int pageSize, CancellationToken ct)
    {
        var query = database.Questions.AsNoTracking().Where(question => question.OwnerTeacherId == ownerId);
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(question => question.Id).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(question => new QuestionSummary(question.Id, question.Type, question.Text)).ToListAsync(ct);
        return new(items, page, pageSize, total);
    }

    public Task<int> CountOwnedAsync(int ownerId, IReadOnlyList<int> ids, CancellationToken ct) =>
        database.Questions.CountAsync(question => question.OwnerTeacherId == ownerId && ids.Contains(question.Id), ct);
}
