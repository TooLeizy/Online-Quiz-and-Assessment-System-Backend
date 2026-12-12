using Online_Quiz_and_Assessment_System_Backend.Models.Datas;
using Online_Quiz_and_Assessment_System_Backend.Models.Dtos;
using Online_Quiz_and_Assessment_System_Backend.Models.Requests;
using Online_Quiz_and_Assessment_System_Backend.Repositories;

namespace Online_Quiz_and_Assessment_System_Backend.Services;

public sealed class AssignmentService(QuizRepository quizzes, ClassRepository classes, AssignmentRepository assignments)
{
    public Task<PagedResponse<TeacherAssignmentSummary>> ListForTeacherAsync(
        int teacherId, int page, int pageSize, CancellationToken ct)
    {
        RequestValidationException.ValidatePage(page, pageSize);
        return assignments.ListForTeacherAsync(teacherId, page, pageSize, ct);
    }

    public async Task<AssignmentResponse?> PublishAsync(int ownerId, int quizId, PublishQuizRequest request,
        CancellationToken ct)
    {
        if (request.ClassId <= 0)
            throw new RequestValidationException("classId", "A class is required.");

        var quiz = await quizzes.FindAsync(ownerId, quizId, ct);
        if (quiz is null || !await classes.ExistsAsync(ownerId, request.ClassId, ct))
            return null;

        if (quiz.Questions.Count == 0)
            throw new RequestValidationException("quizId", "The quiz must contain at least one question.");

        var students = await classes.GetStudentIdsAsync(request.ClassId, ct);
        var now = DateTime.UtcNow;
        if (quiz.TimeLimitMinutes is not > 0 || quiz.SubmissionDeadlineUtc is not DateTime deadline || deadline <= now)
            throw new RequestValidationException("settings", "Set a positive time limit and a future submission deadline.");

        var assignment = new QuizAssignment
        {
            QuizId = quiz.Id,
            ClassId = request.ClassId,
            OwnerTeacherId = ownerId,
            Title = quiz.Title,
            TimeLimitMinutes = quiz.TimeLimitMinutes.Value,
            SubmissionDeadlineUtc = deadline,
            PublishedAtUtc = now,
            Students = students.Select(studentId => new QuizAssignmentStudent { StudentUserId = studentId }).ToList(),
            Questions = quiz.Questions.Select(item => new AssignmentQuestion
            {
                Position = item.Position,
                Type = item.Question.Type,
                Text = item.Question.Text,
                Options = item.Question.Options.Select(option => new AssignmentOption
                {
                    Position = option.Position,
                    Text = option.Text,
                    IsCorrect = option.IsCorrect
                }).ToList()
            }).ToList()
        };
        await assignments.CreateAsync(assignment, ct);
        return new(assignment.Id, quiz.Id, assignment.ClassId, assignment.Title,
            DateTime.SpecifyKind(deadline, DateTimeKind.Utc), students.Count);
    }
}
