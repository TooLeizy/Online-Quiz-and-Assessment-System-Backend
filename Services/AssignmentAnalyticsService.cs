using Online_Quiz_and_Assessment_System_Backend.Models.Dtos;
using Online_Quiz_and_Assessment_System_Backend.Repositories;

namespace Online_Quiz_and_Assessment_System_Backend.Services;

public sealed class AssignmentAnalyticsService(ResultsRepository results)
{
    public async Task<AssignmentAnalyticsResponse?> GetAsync(int assignmentId, int teacherId, CancellationToken ct)
    {
        var data = await results.GetAnalyticsDataAsync(assignmentId, teacherId, ct);
        if (data is null)
            return null;

        var (questions, submissions) = data.Value;
        var count = submissions.Count;
        var distribution = submissions.GroupBy(item => item.Score).OrderBy(group => group.Key)
            .Select(group => new ScoreDistributionItem(group.Key, group.Count())).ToList();
        var correctCounts = submissions.SelectMany(item => item.CorrectQuestionIds).ToLookup(id => id);
        var accuracy = questions.Select(question =>
        {
            var correct = correctCounts[question.Id].Count();
            return new QuestionAccuracyItem(question.Id, question.Position, question.Text, correct,
                count == 0 ? null : Round(100m * correct / count));
        }).ToList();

        return new(assignmentId, count, count == 0 ? null : Round(submissions.Average(item => (decimal)item.Score)),
            distribution, accuracy);
    }

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
