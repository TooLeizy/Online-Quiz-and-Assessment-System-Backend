using Online_Quiz_and_Assessment_System_Backend.Models.Datas;
using Online_Quiz_and_Assessment_System_Backend.Models.Dtos;
using Online_Quiz_and_Assessment_System_Backend.Repositories;

namespace Online_Quiz_and_Assessment_System_Backend.Services;

public sealed class SubmissionService(AttemptRepository attempts, ResultsRepository results)
{
    public async Task<SubmissionConfirmation?> SubmitAsync(int assignmentId, int studentId, CancellationToken ct)
    {
        var (submission, expired) = await attempts.SubmitAsync(assignmentId, studentId, Grade, ct);
        if (expired)
            throw new RequestConflictException("The attempt has expired.");

        return submission is null ? null : new(submission.Id,
            DateTime.SpecifyKind(submission.SubmittedAtUtc, DateTimeKind.Utc));
    }

    public Task<StudentResultResponse?> GetStudentResultAsync(int assignmentId, int studentId, CancellationToken ct) =>
        results.GetStudentResultAsync(assignmentId, studentId, ct);

    public Task<TeacherResultsResponse?> GetTeacherResultsAsync(int assignmentId, int teacherId, CancellationToken ct) =>
        results.GetTeacherResultsAsync(assignmentId, teacherId, ct);

    public Task<ReleaseResultsResponse?> ReleaseAsync(int assignmentId, int teacherId, CancellationToken ct) =>
        results.ReleaseAsync(assignmentId, teacherId, ct);

    private static QuizSubmission Grade(QuizAttempt attempt, IReadOnlyList<AssignmentQuestion> questions, DateTime now)
    {
        var selections = attempt.Answers.ToLookup(item => item.AssignmentQuestionId, item => item.AssignmentOptionId);
        var scores = new List<QuizSubmissionQuestionScore>(questions.Count);
        foreach (var question in questions)
        {
            var correct = question.Options.Where(option => option.IsCorrect).Select(option => option.Id).ToHashSet();
            var selected = selections[question.Id];
            scores.Add(new QuizSubmissionQuestionScore
            {
                AssignmentQuestionId = question.Id,
                AwardedPoints = selected.Any() && correct.SetEquals(selected) ? question.Points : 0
            });
        }

        return new QuizSubmission
        {
            AttemptId = attempt.Id,
            SubmittedAtUtc = now.AddTicks(-(now.Ticks % TimeSpan.TicksPerMillisecond)),
            TotalScore = scores.Sum(item => item.AwardedPoints),
            MaxScore = questions.Sum(item => item.Points),
            QuestionScores = scores
        };
    }
}
