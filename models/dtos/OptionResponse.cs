namespace Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

public sealed record OptionResponse(int Id, string Text, int Position, bool IsCorrect);
