namespace Online_Quiz_and_Assessment_System_Backend.Services;

public sealed class RequestConflictException(string message) : Exception(message);
