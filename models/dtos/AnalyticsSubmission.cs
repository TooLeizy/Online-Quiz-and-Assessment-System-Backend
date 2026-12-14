namespace Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

public sealed record AnalyticsSubmission(int Score, IReadOnlyList<int> CorrectQuestionIds);
