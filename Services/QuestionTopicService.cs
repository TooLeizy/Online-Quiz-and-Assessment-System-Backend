using Online_Quiz_and_Assessment_System_Backend.Models.Datas;
using Online_Quiz_and_Assessment_System_Backend.Models.Dtos;
using Online_Quiz_and_Assessment_System_Backend.Repositories;

namespace Online_Quiz_and_Assessment_System_Backend.Services;

public sealed class QuestionTopicService(QuestionTopicRepository topics)
{
    public Task<List<QuestionTopicResponse>> ListAsync(int ownerId, CancellationToken ct) =>
        topics.ListAsync(ownerId, ct);

    public async Task<QuestionTopicResponse> CreateAsync(int ownerId, string? input, CancellationToken ct)
    {
        var name = input?.Trim();
        if (string.IsNullOrEmpty(name) || name.Length > 150)
            throw new RequestValidationException("name", "Tên chủ đề phải có từ 1 đến 150 ký tự.");

        return await topics.CreateAsync(new QuestionTopic { Name = name, OwnerTeacherId = ownerId }, ct)
            ?? throw new RequestConflictException("Bạn đã có chủ đề với tên này.");
    }
}
