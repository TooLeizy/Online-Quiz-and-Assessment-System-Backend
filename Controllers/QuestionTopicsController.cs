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
[Route("api/question-topics")]
public sealed class QuestionTopicsController(QuestionTopicService topics) : ControllerBase
{
    private int OwnerId => int.Parse(User.FindFirst("sub")!.Value, CultureInfo.InvariantCulture);

    [HttpGet]
    public async Task<ActionResult<List<QuestionTopicResponse>>> List(CancellationToken ct) =>
        Ok(await topics.ListAsync(OwnerId, ct));

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<QuestionTopicResponse>> Create(CreateQuestionTopicRequest request, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, await topics.CreateAsync(OwnerId, request.Name, ct));
}
