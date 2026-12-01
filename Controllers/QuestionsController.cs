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
        CancellationToken ct, [FromQuery] int page = 1, [FromQuery] int pageSize = 20) =>
        Ok(await questions.ListAsync(OwnerId, page, pageSize, ct));
}
