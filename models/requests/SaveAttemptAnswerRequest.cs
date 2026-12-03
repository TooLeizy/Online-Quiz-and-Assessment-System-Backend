namespace Online_Quiz_and_Assessment_System_Backend.Models.Requests;

public sealed record SaveAttemptAnswerRequest([System.ComponentModel.DataAnnotations.Required] IReadOnlyList<int> OptionIds);
