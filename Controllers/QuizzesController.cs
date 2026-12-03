using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Online_Quiz_and_Assessment_System_Backend.Models.Datas;
using Online_Quiz_and_Assessment_System_Backend.Models.Dtos;
using Online_Quiz_and_Assessment_System_Backend.Models.Requests;
using Online_Quiz_and_Assessment_System_Backend.Services;

namespace Online_Quiz_and_Assessment_System_Backend.Controllers;

[ApiController]
[Authorize(Roles = Roles.Teacher)]
[Route("api/quizzes")]
public sealed class QuizzesController(QuizService quizzes, AssignmentService assignments) : ControllerBase
{
    private int OwnerId => int.Parse(User.FindFirst("sub")!.Value, CultureInfo.InvariantCulture);

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<QuizResponse>> Create(SaveQuizRequest request, CancellationToken ct)
    {
        var quiz = await quizzes.CreateAsync(OwnerId, request, ct);
        return CreatedAtAction(nameof(Get), new { id = quiz.Id }, quiz);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<QuizSummary>>> List(
        CancellationToken ct, [FromQuery] int page = 1, [FromQuery] int pageSize = 20) =>
        Ok(await quizzes.ListAsync(OwnerId, page, pageSize, ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<QuizResponse>> Get(int id, CancellationToken ct)
    {
        var quiz = await quizzes.FindAsync(OwnerId, id, ct);
        return quiz is null ? NotFound() : Ok(quiz);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<QuizResponse>> Update(int id, SaveQuizRequest request, CancellationToken ct)
    {
        var quiz = await quizzes.UpdateAsync(OwnerId, id, request, ct);
        return quiz is null ? NotFound() : Ok(quiz);
    }

    [HttpPut("{id:int}/settings")]
    public async Task<ActionResult<QuizResponse>> SaveSettings(int id, SaveQuizSettingsRequest request, CancellationToken ct)
    {
        var quiz = await quizzes.SaveSettingsAsync(OwnerId, id, request, ct);
        return quiz is null ? NotFound() : Ok(quiz);
    }

    [HttpPost("{id:int}/assignments")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<AssignmentResponse>> Publish(int id, PublishQuizRequest request, CancellationToken ct)
    {
        var assignment = await assignments.PublishAsync(OwnerId, id, request, ct);
        return assignment is null ? NotFound() : StatusCode(StatusCodes.Status201Created, assignment);
    }
}
