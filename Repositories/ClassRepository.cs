using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Online_Quiz_and_Assessment_System_Backend.Database;
using Online_Quiz_and_Assessment_System_Backend.Models.Datas;
using Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

namespace Online_Quiz_and_Assessment_System_Backend.Repositories;

public sealed class ClassRepository(QuizDbContext database)
{
    private IQueryable<Class> Owned(int ownerId) => database.Classes.Where(item => item.OwnerTeacherId == ownerId);

    public Task<bool> ExistsAsync(int ownerId, int classId, CancellationToken ct) =>
        Owned(ownerId).AnyAsync(item => item.Id == classId, ct);

    public async Task<ClassResponse> CreateAsync(Class item, CancellationToken ct)
    {
        database.Classes.Add(item);
        await database.SaveChangesAsync(ct);
        return new(item.Id, item.Name);
    }

    public Task<List<ClassResponse>> ListAsync(int ownerId, CancellationToken ct) =>
        Owned(ownerId).OrderBy(item => item.Name).ThenBy(item => item.Id)
            .Select(item => new ClassResponse(item.Id, item.Name)).ToListAsync(ct);

    public async Task<PagedResponse<AdminClassResponse>> ListForAdminAsync(int page, int pageSize, CancellationToken ct)
    {
        var total = await database.Classes.CountAsync(ct);
        var query = from classroom in database.Classes
                    join teacher in database.Users on classroom.OwnerTeacherId equals teacher.Id
                    orderby classroom.Name, classroom.Id
                    select new AdminClassResponse(classroom.Id, classroom.Name, teacher.Id, teacher.FullName ?? teacher.Username);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return new(items, page, pageSize, total);
    }

    public Task<List<ClassStudentResponse>> ListStudentsAsync(int classId, CancellationToken ct) =>
        (from member in database.ClassMembers
         join user in database.Users on member.StudentUserId equals user.Id
         where member.ClassId == classId
         orderby user.FullName, user.PersonCode
         select new ClassStudentResponse(user.FullName!, user.PersonCode!)).ToListAsync(ct);

    public Task<List<int>> GetStudentIdsAsync(int classId, CancellationToken ct) =>
        database.ClassMembers.Where(member => member.ClassId == classId)
            .Select(member => member.StudentUserId).ToListAsync(ct);

    public async Task<bool> TryAddStudentAsync(int classId, int studentId, CancellationToken ct)
    {
        var member = new ClassMember { ClassId = classId, StudentUserId = studentId };
        database.ClassMembers.Add(member);
        try
        {
            await database.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 2601 or 2627 })
        {
            database.Entry(member).State = EntityState.Detached;
            return false;
        }
    }
}
