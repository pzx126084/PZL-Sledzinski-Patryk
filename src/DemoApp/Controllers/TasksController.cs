using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DemoApp.DTOs;
using DemoApp.Services;

namespace DemoApp.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ITaskService _service;
    public TasksController(ITaskService service) => _service = service;

    /// <summary>
    /// Pobiera listę wszystkich zadań.
    /// </summary>
    /// <response code="200">Zwraca listę zadań</response>
    /// <response code="401">Brak lub niepoprawny token JWT</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TaskResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<IEnumerable<TaskResponse>> GetAll([FromQuery] string? status)
    {
        var userName = User.FindFirstValue(ClaimTypes.Name);
        Response.Headers.Append("X-User", userName ?? "unknown");
        return Ok(_service.GetAll(status));
    }

    /// <summary>
    /// Pobiera szczegóły zadania po identyfikatorze.
    /// </summary>
    /// <response code="200">Zwraca znalezione zadanie</response>
    /// <response code="401">Brak autoryzacji</response>
    /// <response code="404">Nie znaleziono zadania</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<TaskResponse> GetById(int id) => _service.GetById(id) is { } task ? Ok(task) : NotFound();

    /// <summary>
    /// Tworzy nowe zadanie (wymaga polityki VerifiedEmployeePolicy - dział IT).
    /// </summary>
    /// <response code="201">Zadanie zostało utworzone</response>
    /// <response code="400">Nieprawidłowe dane wejściowe</response>
    /// <response code="401">Brak autoryzacji</response>
    /// <response code="403">Brak wymaganego uprawnienia (Department=IT)</response>
    [Authorize(Policy = "VerifiedEmployeePolicy")]
    [HttpPost]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult<TaskResponse> Create(CreateTaskRequest request)
    {
        var created = _service.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Aktualizuje istniejące zadanie.
    /// </summary>
    /// <response code="204">Zadanie zaktualizowane</response>
    /// <response code="401">Brak autoryzacji</response>
    /// <response code="404">Nie znaleziono zadania</response>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Update(int id, CreateTaskRequest request) => _service.Update(id, request) ? NoContent() : NotFound();

    /// <summary>
    /// Usuwa zadanie (dostępne wyłącznie dla roli Admin).
    /// </summary>
    /// <response code="204">Zadanie usunięte</response>
    /// <response code="401">Brak autoryzacji</response>
    /// <response code="403">Brak roli Admin</response>
    /// <response code="404">Nie znaleziono zadania</response>
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id) => _service.Delete(id) ? NoContent() : NotFound();
}
