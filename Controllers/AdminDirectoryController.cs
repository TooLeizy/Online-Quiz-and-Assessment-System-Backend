using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Online_Quiz_and_Assessment_System_Backend.Models.Datas;
using Online_Quiz_and_Assessment_System_Backend.Models.Dtos;
using Online_Quiz_and_Assessment_System_Backend.Services;

namespace Online_Quiz_and_Assessment_System_Backend.Controllers;

[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/admin")]
public sealed class AdminDirectoryController(AdminDirectoryService directory) : ControllerBase
{
    [HttpGet("classes")]
    public async Task<ActionResult<PagedResponse<AdminClassResponse>>> ListClasses(
        CancellationToken ct, [FromQuery] int page = 1, [FromQuery] int pageSize = 20) =>
        Ok(await directory.ListClassesAsync(page, pageSize, ct));

    [HttpGet("teachers")]
    public async Task<ActionResult<PagedResponse<UserResponse>>> ListTeachers(
        CancellationToken ct, [FromQuery] int page = 1, [FromQuery] int pageSize = 20) =>
        Ok(await directory.ListUsersAsync(Roles.Teacher, page, pageSize, ct));

    [HttpGet("students")]
    public async Task<ActionResult<PagedResponse<UserResponse>>> ListStudents(
        CancellationToken ct, [FromQuery] int page = 1, [FromQuery] int pageSize = 20) =>
        Ok(await directory.ListUsersAsync(Roles.Student, page, pageSize, ct));
}
