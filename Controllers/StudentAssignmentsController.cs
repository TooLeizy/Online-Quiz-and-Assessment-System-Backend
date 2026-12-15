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
public sealed class StudentAssignmentsController(StudentAssignmentService assignments, SubmissionService submissions) : ControllerBase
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

    [HttpPost("{assignmentId:int}/attempt/submit")]
    public async Task<ActionResult<SubmissionConfirmation>> Submit(int assignmentId, CancellationToken ct)
    {
        var confirmation = await submissions.SubmitAsync(assignmentId, StudentId, ct);
        return confirmation is null ? NotFound() : Ok(confirmation);
    }

    [HttpGet("{assignmentId:int}/result")]
    public async Task<ActionResult<StudentResultResponse>> Result(int assignmentId, CancellationToken ct)
    {
        var result = await submissions.GetStudentResultAsync(assignmentId, StudentId, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPut("{assignmentId:int}/attempt/answers/{questionId:int}")]
    public async Task<IActionResult> SaveAnswer(int assignmentId, int questionId, SaveAttemptAnswerRequest request,
        CancellationToken ct) =>
        await assignments.SaveAnswerAsync(assignmentId, StudentId, questionId, request, ct) ? NoContent() : NotFound();
}
