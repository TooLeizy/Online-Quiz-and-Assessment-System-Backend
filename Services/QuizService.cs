using Online_Quiz_and_Assessment_System_Backend.Models.Datas;
using Online_Quiz_and_Assessment_System_Backend.Models.Dtos;
using Online_Quiz_and_Assessment_System_Backend.Models.Requests;
using Online_Quiz_and_Assessment_System_Backend.Repositories;

namespace Online_Quiz_and_Assessment_System_Backend.Services;

public sealed class QuizService(QuizRepository quizzes, QuestionRepository questions)
{
    public async Task<QuizResponse> CreateAsync(int ownerId, SaveQuizRequest request, CancellationToken ct)
    {
        var items = await PrepareQuestionsAsync(ownerId, request.QuestionIds, ct);
        var quiz = await quizzes.CreateAsync(new Quiz
        {
            OwnerTeacherId = ownerId,
            Title = request.Title.Trim(),
            Questions = items
        }, ct);
        return ToResponse(quiz);
    }

    public Task<PagedResponse<QuizSummary>> ListAsync(int ownerId, int page, int pageSize, CancellationToken ct)
    {
        RequestValidationException.ValidatePage(page, pageSize);
        return quizzes.ListAsync(ownerId, page, pageSize, ct);
    }

    public async Task<QuizResponse?> FindAsync(int ownerId, int id, CancellationToken ct)
    {
        var quiz = await quizzes.FindAsync(ownerId, id, ct);
        return quiz is null ? null : ToResponse(quiz);
    }

    public async Task<QuizResponse?> SaveSettingsAsync(int ownerId, int id, SaveQuizSettingsRequest request,
        CancellationToken ct)
    {
        if (request.TimeLimitMinutes <= 0)
            throw new RequestValidationException("timeLimitMinutes", "Time limit must be greater than zero.");

        var deadlineUtc = request.SubmissionDeadlineUtc.UtcDateTime;
        if (deadlineUtc <= DateTime.UtcNow)
            throw new RequestValidationException("submissionDeadlineUtc", "Submission deadline must be in the future.");

        return await quizzes.SaveSettingsAsync(ownerId, id, request.TimeLimitMinutes, deadlineUtc, ct) == 0
            ? null
            : await FindAsync(ownerId, id, ct);
    }

    public async Task<QuizResponse?> UpdateAsync(int ownerId, int id, SaveQuizRequest request, CancellationToken ct)
    {
        if (!await quizzes.ExistsAsync(ownerId, id, ct))
        {
            return null;
        }

        var items = await PrepareQuestionsAsync(ownerId, request.QuestionIds, ct);
        var quiz = await quizzes.ReplaceAsync(ownerId, id, request.Title.Trim(), items, ct);
        return quiz is null ? null : ToResponse(quiz);
    }

    private async Task<List<QuizQuestion>> PrepareQuestionsAsync(int ownerId, IReadOnlyList<int> ids, CancellationToken ct)
    {
        if (ids.Distinct().Count() != ids.Count)
        {
            throw new RequestValidationException("questionIds", "Danh sách câu hỏi có ID bị trùng.");
        }

        if (ids.Count > 0 && await questions.CountOwnedAsync(ownerId, ids, ct) != ids.Count)
        {
            throw new RequestValidationException("questionIds", "Danh sách có câu hỏi không tồn tại hoặc ngoài ngân hàng của bạn.");
        }

        return ids.Select((id, index) => new QuizQuestion { QuestionId = id, Position = index + 1 }).ToList();
    }

    private static QuizResponse ToResponse(Quiz quiz) =>
        new(quiz.Id, quiz.Title, quiz.Status, quiz.Questions.OrderBy(item => item.Position)
            .Select(item => QuestionService.ToResponse(item.Question)).ToList(), quiz.TimeLimitMinutes,
            quiz.SubmissionDeadlineUtc is DateTime deadline ? DateTime.SpecifyKind(deadline, DateTimeKind.Utc) : null);
}
