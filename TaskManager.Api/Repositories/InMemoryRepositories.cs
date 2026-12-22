using TaskManager.Api.Domain.Entities;
using TaskManager.Api.Domain.Enums;

namespace TaskManager.Api.Repositories;

public class InMemoryTaskRepository : ITaskRepository
{
    private readonly List<TaskItem> _tasks = new()
    {
        new TaskItem { Id = 1, Title = "Zadanie startowe", ProjectId = 1, Status = TaskItemStatus.Todo }
    };

    public TaskItem? GetById(int id) => _tasks.FirstOrDefault(t => t.Id == id);
    public IEnumerable<TaskItem> GetAll() => _tasks;

    public void Add(TaskItem task)
    {
        task.Id = _tasks.Count == 0 ? 1 : _tasks.Max(t => t.Id) + 1;
        _tasks.Add(task);
    }

    public void Update(TaskItem task)
    {
        var existing = GetById(task.Id);
        if (existing is null) return;
        existing.Title = task.Title;
        existing.Status = task.Status;
        existing.DueDate = task.DueDate;
    }

    public void Delete(int id)
    {
        var existing = GetById(id);
        if (existing is not null) _tasks.Remove(existing);
    }
}

public class InMemoryProjectRepository : IProjectRepository
{
    public bool Exists(int id) => id == 1;
}
