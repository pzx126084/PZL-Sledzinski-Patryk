using Moq;
using TaskManager.Api.Domain.Entities;
using TaskManager.Api.Domain.Enums;
using TaskManager.Api.Repositories;
using TaskManager.Api.Services;
using Xunit;

namespace TaskFlow.Tests.Unit;

public class TaskServiceTests
{
    private readonly Mock<ITaskRepository> _taskRepoMock = new();
    private readonly Mock<IProjectRepository> _projectRepoMock = new();
    private readonly Mock<IHolidayService> _holidayServiceMock = new();
    private readonly TaskService _service;

    public TaskServiceTests()
    {
        _service = new TaskService(_taskRepoMock.Object, _projectRepoMock.Object, _holidayServiceMock.Object);
    }

    [Fact]
    public void CreateTask_WithValidData_ShouldCreateTask()
    {
        var req = new CreateTaskRequest("Nowe zadanie", 1, new DateTime(2026, 5, 10));
        _projectRepoMock.Setup(p => p.Exists(1)).Returns(true);
        _taskRepoMock.Setup(r => r.GetAll()).Returns(Enumerable.Empty<TaskItem>());
        _holidayServiceMock.Setup(h => h.IsHoliday(req.DueDate!.Value)).Returns(false);

        var result = _service.CreateTask(req);

        Assert.NotNull(result);
        Assert.Equal("Nowe zadanie", result.Task.Title);
        Assert.Equal(TaskItemStatus.Todo, result.Task.Status);
        Assert.Null(result.Warning);
        _taskRepoMock.Verify(r => r.Add(It.IsAny<TaskItem>()), Times.Once);
    }

    [Fact]
    public void ChangeStatus_TodoToDone_ShouldSucceed()
    {
        var task = new TaskItem { Id = 1, Title = "Test", ProjectId = 1, Status = TaskItemStatus.Todo };
        _taskRepoMock.Setup(r => r.GetById(1)).Returns(task);

        _service.ChangeStatus(1, TaskItemStatus.Done);

        Assert.Equal(TaskItemStatus.Done, task.Status);
        _taskRepoMock.Verify(r => r.Update(task), Times.Once);
    }

    [Fact]
    public void ChangeStatus_DoneToTodo_ShouldFail()
    {
        var task = new TaskItem { Id = 2, Title = "Test", ProjectId = 1, Status = TaskItemStatus.Done };
        _taskRepoMock.Setup(r => r.GetById(2)).Returns(task);

        Assert.Throws<InvalidOperationException>(() => _service.ChangeStatus(2, TaskItemStatus.Todo));
    }

    [Fact]
    public void CreateTask_OnHoliday_ShouldReturnWarning()
    {
        var req = new CreateTaskRequest("Zadanie świąteczne", 1, new DateTime(2026, 12, 25));
        _projectRepoMock.Setup(p => p.Exists(1)).Returns(true);
        _taskRepoMock.Setup(r => r.GetAll()).Returns(Enumerable.Empty<TaskItem>());
        _holidayServiceMock.Setup(h => h.IsHoliday(req.DueDate!.Value)).Returns(true);

        var result = _service.CreateTask(req);

        Assert.NotNull(result.Warning);
        Assert.Contains("święto", result.Warning, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void CreateTask_WithInvalidProject_ShouldFail()
    {
        var req = new CreateTaskRequest("Test", 999);
        _projectRepoMock.Setup(p => p.Exists(999)).Returns(false);

        Assert.Throws<KeyNotFoundException>(() => _service.CreateTask(req));
    }

    [Fact]
    public void CreateTask_WithEmptyTitle_ShouldFail()
    {
        var req = new CreateTaskRequest("", 1);
        _projectRepoMock.Setup(p => p.Exists(1)).Returns(true);

        Assert.Throws<ArgumentException>(() => _service.CreateTask(req));
    }
}
