namespace Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

public sealed record TeacherStudentResult(int StudentId, string FullName, int? Score, int? MaxScore);
