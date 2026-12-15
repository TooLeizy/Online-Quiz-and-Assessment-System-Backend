using Microsoft.EntityFrameworkCore;
using Online_Quiz_and_Assessment_System_Backend.Database;
using Online_Quiz_and_Assessment_System_Backend.Models.Datas;
using Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

namespace Online_Quiz_and_Assessment_System_Backend.Repositories;

public sealed class AssignmentRepository(QuizDbContext database)
{
    public async Task<PagedResponse<TeacherAssignmentSummary>> ListForTeacherAsync(
        int teacherId, int page, int pageSize, CancellationToken ct)
    {
        var owned = database.QuizAssignments.AsNoTracking().Where(item => item.OwnerTeacherId == teacherId);
        var totalItems = await owned.CountAsync(ct);
        var items = await (from assignment in owned
                           join classroom in database.Classes on assignment.ClassId equals classroom.Id
                           orderby assignment.PublishedAtUtc descending, assignment.Id descending
                           select new TeacherAssignmentSummary(assignment.Id, assignment.QuizId, assignment.Title,
                               assignment.ClassId, classroom.Name, assignment.PublishedAtUtc,
                               assignment.SubmissionDeadlineUtc, assignment.ScoresReleasedAtUtc))
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

        return new(items.Select(item => item with
        {
            PublishedAtUtc = DateTime.SpecifyKind(item.PublishedAtUtc, DateTimeKind.Utc),
            SubmissionDeadlineUtc = DateTime.SpecifyKind(item.SubmissionDeadlineUtc, DateTimeKind.Utc),
            ScoresReleasedAtUtc = item.ScoresReleasedAtUtc is DateTime released
                ? DateTime.SpecifyKind(released, DateTimeKind.Utc) : null
        }).ToList(), page, pageSize, totalItems);
    }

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
