using DemoApp.DTOs;
namespace DemoApp.Services;
public class TaskService : ITaskService
{
    private static readonly List<TaskResponse> _tasks = new()
    {
        new TaskResponse(1, "Zrobić zadanie 5", "Nauczyć się API", "Todo")
    };

    public IEnumerable<TaskResponse> GetAll(string? status) =>
        string.IsNullOrWhiteSpace(status) ? _tasks : _tasks.Where(t => t.Status.Equals(status, StringComparison.OrdinalIgnoreCase));

    public TaskResponse? GetById(int id) => _tasks.FirstOrDefault(t => t.Id == id);

    public TaskResponse Create(CreateTaskRequest request)
    {
        int newId = _tasks.Any() ? _tasks.Max(t => t.Id) + 1 : 1;
        var created = new TaskResponse(newId, request.Title, request.Description, request.Status);
        _tasks.Add(created);
        return created;
    }

    public bool Update(int id, CreateTaskRequest request)
    {
        var index = _tasks.FindIndex(t => t.Id == id);
        if (index == -1) return false;
        _tasks[index] = new TaskResponse(id, request.Title, request.Description, request.Status);
        return true;
    }

    public bool Delete(int id)
    {
        var task = GetById(id);
        if (task is null) return false;
        _tasks.Remove(task);
        return true;
    }
}
