namespace Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

public sealed record AssignmentAnalyticsResponse(int AssignmentId, int SubmissionCount, decimal? AverageScore, IReadOnlyList<ScoreDistributionItem> ScoreDistribution, IReadOnlyList<QuestionAccuracyItem> Questions);
