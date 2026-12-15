using Online_Quiz_and_Assessment_System_Backend.Models.Dtos;
using Online_Quiz_and_Assessment_System_Backend.Repositories;

namespace Online_Quiz_and_Assessment_System_Backend.Services;

public sealed class AdminDirectoryService(ClassRepository classes, UserRepository users)
{
    public Task<PagedResponse<AdminClassResponse>> ListClassesAsync(int page, int pageSize, CancellationToken ct)
    {
        RequestValidationException.ValidatePage(page, pageSize);
        return classes.ListForAdminAsync(page, pageSize, ct);
    }

    public Task<PagedResponse<UserResponse>> ListUsersAsync(string role, int page, int pageSize, CancellationToken ct)
    {
        RequestValidationException.ValidatePage(page, pageSize);
        return users.ListByRoleAsync(role, page, pageSize, ct);
    }
}
