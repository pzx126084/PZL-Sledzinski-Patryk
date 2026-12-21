using TaskManager.Api.Domain.Entities;
using TaskManager.Api.Domain.Enums;
using TaskManager.Api.Repositories;

namespace TaskManager.Api.Services;

public interface IHolidayService
{
    bool IsHoliday(DateTime date);
}

public class DefaultHolidayService : IHolidayService
{
    public bool IsHoliday(DateTime date) => date.Month == 12 && date.Day == 25;
}

public record CreateTaskRequest(string Title, int ProjectId, DateTime? DueDate = null);
public record TaskResult(TaskItem Task, string? Warning = null);

public class TaskService
{
    private readonly ITaskRepository _tasks;
    private readonly IProjectRepository _projects;
    private readonly IHolidayService _holidays;

    public TaskService(
        ITaskRepository tasks,
        IProjectRepository projects,
        IHolidayService holidays)
    {
        _tasks = tasks;
        _projects = projects;
        _holidays = holidays;
    }

    public TaskItem? GetById(int id) => _tasks.GetById(id);

    public TaskResult CreateTask(CreateTaskRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ValidateNewTask(request);

        var task = new TaskItem
        {
            Title = request.Title,
            ProjectId = request.ProjectId,
            DueDate = request.DueDate,
            Status = TaskItemStatus.Todo
        };

        _tasks.Add(task);

        return new TaskResult(task, BuildDueDateWarning(request.DueDate));
    }

    public void ChangeStatus(int id, TaskItemStatus newStatus)
    {
        var task = _tasks.GetById(id) ?? throw new KeyNotFoundException("Task not found.");

        if (task.Status == TaskItemStatus.Done && newStatus == TaskItemStatus.Todo)
            throw new InvalidOperationException("Cannot change status from Done to Todo.");

        task.Status = newStatus;
        _tasks.Update(task);
    }

    public void Delete(int id) => _tasks.Delete(id);

    private void ValidateNewTask(CreateTaskRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ArgumentException("Title cannot be empty.");

        if (!_projects.Exists(request.ProjectId))
            throw new KeyNotFoundException("Project not found.");

        if (TaskTitleExistsInProject(request.Title, request.ProjectId))
            throw new InvalidOperationException("Task with this title already exists in the project.");
    }

    private bool TaskTitleExistsInProject(string title, int projectId) =>
        _tasks.GetAll().Any(task =>
            task.Title.Equals(title, StringComparison.OrdinalIgnoreCase) &&
            task.ProjectId == projectId);

    private string? BuildDueDateWarning(DateTime? dueDate) =>
        dueDate.HasValue && _holidays.IsHoliday(dueDate.Value)
            ? "Uwaga: wybrany termin przypada w święto."
            : null;
}
