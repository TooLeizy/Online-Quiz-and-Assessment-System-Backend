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
[Route("api/classes")]
public sealed class ClassesController(ClassService classes, StudentImportService studentImport) : ControllerBase
{
    private int OwnerId => int.Parse(User.FindFirst("sub")!.Value, CultureInfo.InvariantCulture);

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<ClassResponse>> Create(CreateClassRequest request, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, await classes.CreateAsync(OwnerId, request, ct));

    [HttpGet]
    public async Task<ActionResult<List<ClassResponse>>> List(CancellationToken ct) =>
        Ok(await classes.ListAsync(OwnerId, ct));

    [HttpGet("{classId:int}/students")]
    public async Task<ActionResult<List<ClassStudentResponse>>> Students(int classId, CancellationToken ct)
    {
        var students = await classes.ListStudentsAsync(OwnerId, classId, ct);
        return students is null ? NotFound() : Ok(students);
    }

    [HttpPost("{classId:int}/students/import")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(StudentImportService.MaxFileBytes + 64 * 1024)]
    public async Task<ActionResult<StudentImportResponse>> ImportStudents(
        int classId, IFormFile? file, CancellationToken ct)
    {
        var result = await studentImport.ImportAsync(OwnerId, classId, file, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost("{classId:int}/students")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<ClassStudentResponse>> AddStudent(
        int classId, AddClassStudentRequest request, CancellationToken ct)
    {
        var student = await classes.AddStudentAsync(OwnerId, classId, request, ct);
        return student is null ? NotFound() : StatusCode(StatusCodes.Status201Created, student);
    }
}
