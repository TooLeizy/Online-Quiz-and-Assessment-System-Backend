using Microsoft.EntityFrameworkCore;
using Online_Quiz_and_Assessment_System_Backend.Database;
using Online_Quiz_and_Assessment_System_Backend.Models.Datas;
using Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

namespace Online_Quiz_and_Assessment_System_Backend.Repositories;

public sealed class AssignmentRepository(QuizDbContext database)
{
    public async Task CreateAsync(QuizAssignment assignment, CancellationToken ct)
    {
        database.QuizAssignments.Add(assignment);
        await database.SaveChangesAsync(ct);
    }

    public Task<QuizAssignment?> FindForStudentAsync(int assignmentId, int studentId, CancellationToken ct) =>
        database.QuizAssignments.AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == assignmentId
                && item.Students.Any(student => student.StudentUserId == studentId), ct);

    public Task<QuizAssignment?> FindContentAsync(int assignmentId, int studentId, CancellationToken ct) =>
        database.QuizAssignments.AsNoTracking()
            .Include(item => item.Questions).ThenInclude(question => question.Options)
            .SingleOrDefaultAsync(item => item.Id == assignmentId
                && item.Students.Any(student => student.StudentUserId == studentId), ct);

    public Task<AssignmentQuestion?> FindQuestionAsync(int assignmentId, int questionId, CancellationToken ct) =>
        database.AssignmentQuestions.AsNoTracking().Include(question => question.Options)
            .SingleOrDefaultAsync(question => question.AssignmentId == assignmentId && question.Id == questionId, ct);

    public Task<List<StudentAssignmentResponse>> ListForStudentAsync(int studentId, DateTime nowUtc, CancellationToken ct) =>
        (from assignment in database.QuizAssignments
         join attempt in database.QuizAttempts.Where(item => item.StudentUserId == studentId)
             on assignment.Id equals attempt.AssignmentId into attempts
         from attempt in attempts.DefaultIfEmpty()
         where assignment.Students.Any(student => student.StudentUserId == studentId)
         orderby assignment.SubmissionDeadlineUtc, assignment.Id
         select new StudentAssignmentResponse(assignment.Id, assignment.Title, assignment.SubmissionDeadlineUtc,
             attempt != null
                 ? (attempt.Submission != null ? "Submitted" : attempt.ExpiresAtUtc <= nowUtc ? "Expired" : "InProgress")
                 : (assignment.SubmissionDeadlineUtc <= nowUtc ? "Expired" : "NotStarted"))).ToListAsync(ct);
}
