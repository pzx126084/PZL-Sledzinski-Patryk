using DemoApp.DTOs;
using DemoApp.Exceptions;

namespace DemoApp.Services;

public class TaskService : ITaskService
{
    private readonly ILogger<TaskService> _logger;
    private static readonly List<TaskResponse> _tasks = new()
    {
        new TaskResponse(1, "Zrobić zadanie 5", "Nauczyć się API", "Todo")
    };

    public TaskService(ILogger<TaskService> logger)
    {
        _logger = logger;
    }

    public IEnumerable<TaskResponse> GetAll(string? status)
    {
        _logger.LogInformation("Pobieranie listy zadań. Filtr statusu: {Status}", status ?? "brak");
        return string.IsNullOrWhiteSpace(status)
            ? _tasks
            : _tasks.Where(t => t.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
    }

    public TaskResponse? GetById(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task is null)
            throw new NotFoundException($"Zadanie o ID {id} nie zostało znalezione.", "TASK_NOT_FOUND");

        return task;
    }

    public TaskResponse Create(CreateTaskRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title) || request.Title.Length < 3)
            throw new BadRequestException("Tytuł zadania musi mieć minimum 3 znaki.", "INVALID_TASK_TITLE");

        if (request.Title.Equals("CRASH", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Symulacja krytycznej awarii bazy danych z poufnym connection stringiem: Server=prod-db;Password=TajneHaslo123!");

        if (_tasks.Any(t => t.Title.Equals(request.Title, StringComparison.OrdinalIgnoreCase)))
            throw new BusinessConflictException($"Zadanie o tytule '{request.Title}' już istnieje.", "DUPLICATE_TASK_TITLE");

        int newId = _tasks.Any() ? _tasks.Max(t => t.Id) + 1 : 1;
        var created = new TaskResponse(newId, request.Title, request.Description, request.Status);
        _tasks.Add(created);

        _logger.LogInformation("Utworzono nowe zadanie o ID {TaskId} ze statusem {Status}", created.Id, created.Status);
        return created;
    }

    public bool Update(int id, CreateTaskRequest request)
    {
        var index = _tasks.FindIndex(t => t.Id == id);
        if (index == -1)
            throw new NotFoundException($"Nie można zaktualizować. Zadanie o ID {id} nie istnieje.", "TASK_NOT_FOUND");

        _tasks[index] = new TaskResponse(id, request.Title, request.Description, request.Status);
        _logger.LogInformation("Zaktualizowano zadanie o ID {TaskId}", id);
        return true;
    }

    public bool Delete(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task is null)
            throw new NotFoundException($"Nie można usunąć. Zadanie o ID {id} nie istnieje.", "TASK_NOT_FOUND");

        _tasks.Remove(task);
        _logger.LogInformation("Usunięto zadanie o ID {TaskId}", id);
        return true;
    }
}
