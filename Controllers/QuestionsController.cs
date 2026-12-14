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
[Route("api/questions")]
public sealed class QuestionsController(QuestionService questions) : ControllerBase
{
    private int OwnerId => int.Parse(User.FindFirst("sub")!.Value, CultureInfo.InvariantCulture);

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<QuestionResponse>> Create(CreateQuestionRequest request, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, await questions.CreateAsync(OwnerId, request, ct));

    [HttpGet]
    public async Task<ActionResult<PagedResponse<QuestionSummary>>> List(
        CancellationToken ct, [FromQuery] int page = 1, [FromQuery] int pageSize = 20,
        [FromQuery] string? keyword = null, [FromQuery] int? topicId = null) =>
        Ok(await questions.ListAsync(OwnerId, page, pageSize, ct, keyword, topicId));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<QuestionResponse>> Get(int id, CancellationToken ct)
    {
        var question = await questions.FindAsync(OwnerId, id, ct);
        return question is null ? NotFound() : Ok(question);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<QuestionResponse>> Update(int id, CreateQuestionRequest request, CancellationToken ct)
    {
        var question = await questions.UpdateAsync(OwnerId, id, request, ct);
        return question is null ? NotFound() : Ok(question);
    }
}
