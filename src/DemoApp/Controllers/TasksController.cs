using Microsoft.AspNetCore.Mvc;
using DemoApp.DTOs;
using DemoApp.Services;
namespace DemoApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _service;
    public TasksController(ITaskService service) => _service = service;

    [HttpGet]
    public ActionResult<IEnumerable<TaskResponse>> GetAll([FromQuery] string? status) => Ok(_service.GetAll(status));

    [HttpGet("{id}")]
    public ActionResult<TaskResponse> GetById(int id) => _service.GetById(id) is { } task ? Ok(task) : NotFound();

    [HttpPost]
    public ActionResult<TaskResponse> Create(CreateTaskRequest request)
    {
        var created = _service.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, CreateTaskRequest request) => _service.Update(id, request) ? NoContent() : NotFound();

    [HttpDelete("{id}")]
    public IActionResult Delete(int id) => _service.Delete(id) ? NoContent() : NotFound();
}
