using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Online_Quiz_and_Assessment_System_Backend.Database;
using Online_Quiz_and_Assessment_System_Backend.Models.Datas;
using Online_Quiz_and_Assessment_System_Backend.Models.Dtos;

namespace Online_Quiz_and_Assessment_System_Backend.Repositories;

public sealed class UserRepository(QuizDbContext database)
{
    public Task<User?> FindByUsernameAsync(string username, CancellationToken ct) =>
        database.Users.AsNoTracking().SingleOrDefaultAsync(user => user.Username == username, ct);

    public Task<User?> FindByIdAsync(int id, CancellationToken ct) =>
        database.Users.AsNoTracking().SingleOrDefaultAsync(user => user.Id == id, ct);

    public Task<List<User>> FindStudentsByCodeAsync(string code, CancellationToken ct) =>
        database.Users.AsNoTracking().Where(user => user.Role == Roles.Student && user.PersonCode == code)
            .Take(2).ToListAsync(ct);

    public async Task<PagedResponse<UserResponse>> ListByRoleAsync(string role, int page, int pageSize, CancellationToken ct)
    {
        var query = database.Users.AsNoTracking().Where(user => user.Role == role);
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(user => user.FullName).ThenBy(user => user.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(user => new UserResponse(user.Id, user.Username, user.Role, user.PersonCode, user.FullName, user.Gender))
            .ToListAsync(ct);
        return new(items, page, pageSize, total);
    }

    public Task<bool> AdminExistsAsync(CancellationToken ct) =>
        database.Users.AnyAsync(user => user.Role == Roles.Admin, ct);

    public Task<bool> PersonCodeExistsAsync(string code, CancellationToken ct) =>
        database.Users.AnyAsync(user => user.PersonCode == code, ct);

    public async Task<bool> TryCreateAsync(User user, CancellationToken ct)
    {
        database.Users.Add(user);
        try
        {
            await database.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is SqlException { Number: 2601 or 2627 })
        {
            database.Entry(user).State = EntityState.Detached;
            return false;
        }
    }
}
