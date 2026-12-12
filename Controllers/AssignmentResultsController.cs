using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Online_Quiz_and_Assessment_System_Backend.Models.Datas;
using Online_Quiz_and_Assessment_System_Backend.Models.Dtos;
using Online_Quiz_and_Assessment_System_Backend.Services;

namespace Online_Quiz_and_Assessment_System_Backend.Controllers;

[ApiController]
[Authorize(Roles = Roles.Teacher)]
[Route("api/assignments/{assignmentId:int}/results")]
public sealed class AssignmentResultsController(SubmissionService submissions) : ControllerBase
{
    private int TeacherId => int.Parse(User.FindFirst("sub")!.Value, CultureInfo.InvariantCulture);

    [HttpGet]
    public async Task<ActionResult<TeacherResultsResponse>> Get(int assignmentId, CancellationToken ct)
    {
        var result = await submissions.GetTeacherResultsAsync(assignmentId, TeacherId, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPut("release")]
    public async Task<ActionResult<ReleaseResultsResponse>> Release(int assignmentId, CancellationToken ct)
    {
        var result = await submissions.ReleaseAsync(assignmentId, TeacherId, ct);
        return result is null ? NotFound() : Ok(result);
    }
}
