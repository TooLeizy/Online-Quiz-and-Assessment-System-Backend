using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Online_Quiz_and_Assessment_System_Backend.Models.Datas;
using Online_Quiz_and_Assessment_System_Backend.Models.Dtos;
using Online_Quiz_and_Assessment_System_Backend.Models.Requests;
using Online_Quiz_and_Assessment_System_Backend.Services;

namespace Online_Quiz_and_Assessment_System_Backend.Controllers;

[ApiController]
[Authorize(Roles = Roles.Student)]
[Route("api/student/assignments")]
public sealed class StudentAssignmentsController(StudentAssignmentService assignments) : ControllerBase
{
    private int StudentId => int.Parse(User.FindFirst("sub")!.Value, CultureInfo.InvariantCulture);

    [HttpGet]
    public async Task<ActionResult<List<StudentAssignmentResponse>>> List(CancellationToken ct) =>
        Ok(await assignments.ListAsync(StudentId, ct));

    [HttpPost("{assignmentId:int}/attempt")]
    public async Task<ActionResult<StudentAttemptResponse>> Start(int assignmentId, CancellationToken ct)
    {
        var attempt = await assignments.StartAsync(assignmentId, StudentId, ct);
        return attempt is null ? NotFound() : Ok(attempt);
    }

    [HttpGet("{assignmentId:int}/attempt")]
    public async Task<ActionResult<StudentAttemptResponse>> Open(int assignmentId, CancellationToken ct)
    {
        var attempt = await assignments.OpenAsync(assignmentId, StudentId, ct);
        return attempt is null ? NotFound() : Ok(attempt);
    }

    [HttpPut("{assignmentId:int}/attempt/answers/{questionId:int}")]
    public async Task<IActionResult> SaveAnswer(int assignmentId, int questionId, SaveAttemptAnswerRequest request,
        CancellationToken ct) =>
        await assignments.SaveAnswerAsync(assignmentId, StudentId, questionId, request, ct) ? NoContent() : NotFound();
}
