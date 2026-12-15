using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Online_Quiz_and_Assessment_System_Backend.Database;
using Online_Quiz_and_Assessment_System_Backend.Models.Datas;
using Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

namespace Online_Quiz_and_Assessment_System_Backend.Repositories;

public sealed class QuestionTopicRepository(QuizDbContext database)
{
    public Task<bool> ExistsAsync(int ownerId, int id, CancellationToken ct) =>
        database.QuestionTopics.AnyAsync(topic => topic.OwnerTeacherId == ownerId && topic.Id == id, ct);

    public Task<List<QuestionTopicResponse>> ListAsync(int ownerId, CancellationToken ct) =>
        database.QuestionTopics.Where(topic => topic.OwnerTeacherId == ownerId)
            .OrderBy(topic => topic.Name).ThenBy(topic => topic.Id)
            .Select(topic => new QuestionTopicResponse(topic.Id, topic.Name)).ToListAsync(ct);

    public async Task<QuestionTopicResponse?> CreateAsync(QuestionTopic topic, CancellationToken ct)
    {
        database.QuestionTopics.Add(topic);
        try
        {
            await database.SaveChangesAsync(ct);
            return new(topic.Id, topic.Name);
        }
        catch (DbUpdateException error) when (error.InnerException is SqlException { Number: 2601 or 2627 })
        {
            database.Entry(topic).State = EntityState.Detached;
            return null;
        }
    }
}
