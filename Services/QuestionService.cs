using Online_Quiz_and_Assessment_System_Backend.Models.Datas;
using Online_Quiz_and_Assessment_System_Backend.Models.Dtos;
using Online_Quiz_and_Assessment_System_Backend.Models.Requests;
using Online_Quiz_and_Assessment_System_Backend.Repositories;

namespace Online_Quiz_and_Assessment_System_Backend.Services;

public sealed class QuestionService(QuestionRepository questions)
{
    public async Task<QuestionResponse> CreateAsync(int ownerId, CreateQuestionRequest request, CancellationToken ct)
    {
        var options = new List<QuestionOption>();
        foreach (var option in request.Options)
        {
            if (option is null || string.IsNullOrWhiteSpace(option.Text) || option.IsCorrect is not bool isCorrect)
            {
                throw new RequestValidationException("options", "Mỗi phương án phải có nội dung và giá trị isCorrect.");
            }

            options.Add(new QuestionOption
            {
                Text = option.Text.Trim(),
                IsCorrect = isCorrect,
                Position = options.Count + 1
            });
        }

        var correctCount = options.Count(option => option.IsCorrect);
        switch (request.Type)
        {
            case "MultipleChoice":
                if (options.Count != 4 || correctCount != 1)
                    throw new RequestValidationException("options", "Câu chọn một phải có đúng 4 phương án và 1 đáp án đúng.");
                break;
            case "MultipleSelect":
                if (correctCount < 2)
                    throw new RequestValidationException("options", "Câu chọn nhiều phải có ít nhất 2 đáp án đúng.");
                break;
            case "TrueFalse":
                if (options.Count != 2 || correctCount != 1 ||
                    !options.Any(option => option.Text == "True") || !options.Any(option => option.Text == "False"))
                    throw new RequestValidationException("options", "Câu đúng/sai phải có hai phương án True và False, với 1 đáp án đúng.");
                break;
            default:
                throw new RequestValidationException("type", "Loại câu hỏi không hợp lệ.");
        }

        var question = new Question
        {
            OwnerTeacherId = ownerId,
            Type = request.Type,
            Text = request.Text.Trim(),
            Options = options
        };
        await questions.CreateAsync(question, ct);
        return ToResponse(question);
    }

    public Task<PagedResponse<QuestionSummary>> ListAsync(int ownerId, int page, int pageSize, CancellationToken ct)
    {
        RequestValidationException.ValidatePage(page, pageSize);
        return questions.ListAsync(ownerId, page, pageSize, ct);
    }

    internal static QuestionResponse ToResponse(Question question) =>
        new(question.Id, question.Type, question.Text, question.Options.OrderBy(option => option.Position)
            .Select(option => new OptionResponse(option.Id, option.Text, option.Position, option.IsCorrect)).ToList());
}
