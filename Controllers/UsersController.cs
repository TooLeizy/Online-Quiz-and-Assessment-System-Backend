using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Online_Quiz_and_Assessment_System_Backend.Models.Datas;
using Online_Quiz_and_Assessment_System_Backend.Models.Dtos;
using Online_Quiz_and_Assessment_System_Backend.Models.Requests;
using Online_Quiz_and_Assessment_System_Backend.Services;

namespace Online_Quiz_and_Assessment_System_Backend.Controllers;

[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/users")]
public sealed class UsersController(AccountService accounts) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<UserResponse>> Create(CreateUserRequest request, CancellationToken ct)
    {
        var response = await accounts.CreateAsync(request, ct);
        return response is null
            ? Problem(statusCode: 409, title: "Tên đăng nhập hoặc mã đã tồn tại trong phạm vi yêu cầu.")
            : StatusCode(StatusCodes.Status201Created, response);
    }
}
