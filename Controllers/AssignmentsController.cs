using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Online_Quiz_and_Assessment_System_Backend.Models.Datas;
using Online_Quiz_and_Assessment_System_Backend.Models.Dtos;
using Online_Quiz_and_Assessment_System_Backend.Services;

namespace Online_Quiz_and_Assessment_System_Backend.Controllers;

[ApiController]
[Authorize(Roles = Roles.Teacher)]
[Route("api/assignments")]
public sealed class AssignmentsController(AssignmentService assignments) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<TeacherAssignmentSummary>>> List(
        CancellationToken ct, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var teacherId = int.Parse(User.FindFirst("sub")!.Value, CultureInfo.InvariantCulture);
        return Ok(await assignments.ListForTeacherAsync(teacherId, page, pageSize, ct));
    }
}
