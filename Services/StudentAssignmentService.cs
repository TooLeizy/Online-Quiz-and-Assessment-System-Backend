using Online_Quiz_and_Assessment_System_Backend.Models.Datas;
using Online_Quiz_and_Assessment_System_Backend.Models.Dtos;
using Online_Quiz_and_Assessment_System_Backend.Models.Requests;
using Online_Quiz_and_Assessment_System_Backend.Repositories;

namespace Online_Quiz_and_Assessment_System_Backend.Services;

public sealed class StudentAssignmentService(AssignmentRepository assignments, AttemptRepository attempts)
{
    public async Task<List<StudentAssignmentResponse>> ListAsync(int studentId, CancellationToken ct)
    {
        var items = await assignments.ListForStudentAsync(studentId, DateTime.UtcNow, ct);
        return items.Select(item => item with
        {
            SubmissionDeadlineUtc = DateTime.SpecifyKind(item.SubmissionDeadlineUtc, DateTimeKind.Utc)
        }).ToList();
    }

    public async Task<StudentAttemptResponse?> StartAsync(int assignmentId, int studentId, CancellationToken ct)
    {
        var assignment = await assignments.FindForStudentAsync(assignmentId, studentId, ct);
        if (assignment is null)
            return null;

        var now = DateTime.UtcNow;
        if (await attempts.FindAsync(assignmentId, studentId, ct) is null)
        {
            if (assignment.SubmissionDeadlineUtc <= now)
                throw new RequestConflictException("The submission deadline has passed.");

            var timeLimitEnd = now.AddMinutes(assignment.TimeLimitMinutes);
            await attempts.CreateAsync(new QuizAttempt
            {
                AssignmentId = assignmentId,
                StudentUserId = studentId,
                StartedAtUtc = now,
                ExpiresAtUtc = timeLimitEnd < assignment.SubmissionDeadlineUtc
                    ? timeLimitEnd : assignment.SubmissionDeadlineUtc
            }, ct);
        }

        return await OpenAsync(assignmentId, studentId, ct);
    }

    public async Task<StudentAttemptResponse?> OpenAsync(int assignmentId, int studentId, CancellationToken ct)
    {
        var attempt = await attempts.FindWithAnswersAsync(assignmentId, studentId, ct);
        if (attempt is null)
            return null;

        var assignment = await assignments.FindContentAsync(assignmentId, studentId, ct);
        if (assignment is null)
            return null;

        var selections = attempt.Answers.ToLookup(answer => answer.AssignmentQuestionId, answer => answer.AssignmentOptionId);
        var questions = assignment.Questions.OrderBy(question => question.Position).Select(question =>
            new StudentQuestionResponse(question.Id, question.Type, question.Text,
                question.Options.OrderBy(option => option.Position)
                    .Select(option => new StudentOptionResponse(option.Id, option.Text)).ToList(),
                selections[question.Id].Order().ToList())).ToList();
        var now = DateTime.UtcNow;
        return new(attempt.Id, assignmentId, assignment.Title, DateTime.SpecifyKind(attempt.ExpiresAtUtc, DateTimeKind.Utc),
            now, attempt.Submission is not null ? "Submitted" : attempt.ExpiresAtUtc <= now ? "Expired" : "InProgress", questions);
    }

    public async Task<bool> SaveAnswerAsync(int assignmentId, int studentId, int questionId,
        SaveAttemptAnswerRequest request, CancellationToken ct)
    {
        var attempt = await attempts.FindAsync(assignmentId, studentId, ct);
        if (attempt is null)
            return false;
        if (attempt.ExpiresAtUtc <= DateTime.UtcNow)
            throw new RequestConflictException("The attempt has expired.");

        var question = await assignments.FindQuestionAsync(assignmentId, questionId, ct);
        if (question is null)
            return false;

        var ids = request.OptionIds.ToHashSet();
        if (ids.Count != request.OptionIds.Count || !ids.IsSubsetOf(question.Options.Select(option => option.Id)))
            throw new RequestValidationException("optionIds", "Options must be distinct and belong to this question.");
        if (question.Type != "MultipleSelect" && ids.Count > 1)
            throw new RequestValidationException("optionIds", "This question accepts at most one option.");

        if (!await attempts.ReplaceAnswerAsync(assignmentId, studentId, attempt.Id, questionId, request.OptionIds, ct))
            throw new RequestConflictException("The attempt has expired or has already been submitted.");

        return true;
    }
}
