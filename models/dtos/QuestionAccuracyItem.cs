namespace Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

public sealed record QuestionAccuracyItem(int QuestionId, int Position, string Text, int CorrectCount, decimal? CorrectResponsePercentage);
