using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Online_Quiz_and_Assessment_System_Backend.Models.Datas;
using Online_Quiz_and_Assessment_System_Backend.Models.Dtos;
using Online_Quiz_and_Assessment_System_Backend.Services;

namespace Online_Quiz_and_Assessment_System_Backend.Controllers;

[ApiController]
[Authorize(Roles = Roles.Student + "," + Roles.Teacher)]
[Route("api/users/me")]
public sealed class ProfileController(AccountService accounts) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<UserResponse>> Get(CancellationToken ct)
    {
        var id = int.Parse(User.FindFirst("sub")!.Value, CultureInfo.InvariantCulture);
        var profile = await accounts.GetProfileAsync(id, ct);
        return profile is null ? NotFound() : Ok(profile);
    }
}
