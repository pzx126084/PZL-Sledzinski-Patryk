using Moq;
using Xunit;
using TaskFlow.Api.Models;
using TaskFlow.Api.Repositories;
using TaskFlow.Api.Services;

namespace TaskFlow.Tests.Unit;

public class TaskServiceTests
{
    private readonly Mock<ITaskRepository> _taskRepoMock;
    private readonly Mock<IProjectRepository> _projectRepoMock;
    private readonly Mock<IHolidayService> _holidayServiceMock;
    private readonly TaskService _service;

    public TaskServiceTests()
    {
        _taskRepoMock = new Mock<ITaskRepository>();
        _projectRepoMock = new Mock<IProjectRepository>();
        _holidayServiceMock = new Mock<IHolidayService>();
        _service = new TaskService(_taskRepoMock.Object, _projectRepoMock.Object, _holidayServiceMock.Object);
    }

    [Fact]
    public void CreateTask_WithValidData_ShouldCreateTask()
    {
        var dto = new CreateTaskDto { Title = "Nowe zadanie", ProjectId = 1, DueDate = new DateTime(2026, 5, 10) };
        _projectRepoMock.Setup(p => p.Exists(1)).Returns(true);
        _holidayServiceMock.Setup(h => h.IsHoliday(dto.DueDate)).Returns(false);

        var result = _service.CreateTask(dto);

        Assert.NotNull(result);
        Assert.Equal("Nowe zadanie", result.Title);
        Assert.Equal(TaskStatus.Todo, result.Status);
        _taskRepoMock.Verify(r => r.Add(It.IsAny<TaskItem>()), Times.Once);
    }

    [Fact]
    public void ChangeStatus_TodoToDone_ShouldSucceed()
    {
        var task = new TaskItem { Id = 1, Status = TaskStatus.Todo };
        _taskRepoMock.Setup(r => r.GetById(1)).Returns(task);

        _service.ChangeStatus(1, TaskStatus.Done);

        Assert.Equal(TaskStatus.Done, task.Status);
        _taskRepoMock.Verify(r => r.Update(task), Times.Once);
    }

    [Fact]
    public void ChangeStatus_DoneToTodo_ShouldFail()
    {
        var task = new TaskItem { Id = 2, Status = TaskStatus.Done };
        _taskRepoMock.Setup(r => r.GetById(2)).Returns(task);

        Assert.Throws<InvalidOperationException>(() => _service.ChangeStatus(2, TaskStatus.Todo));
    }

    [Fact]
    public void CreateTask_OnHoliday_ShouldReturnWarning()
    {
        var dto = new CreateTaskDto { Title = "Zadanie świąteczne", ProjectId = 1, DueDate = new DateTime(2026, 12, 25) };
        _projectRepoMock.Setup(p => p.Exists(1)).Returns(true);
        _holidayServiceMock.Setup(h => h.IsHoliday(dto.DueDate)).Returns(true);

        var result = _service.CreateTask(dto);

        Assert.NotNull(result);
        Assert.Contains("święto", result.Warning, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void CreateTask_WithInvalidProject_ShouldFail()
    {
        var dto = new CreateTaskDto { Title = "Test", ProjectId = 999, DueDate = DateTime.UtcNow.AddDays(1) };
        _projectRepoMock.Setup(p => p.Exists(999)).Returns(false);

        Assert.Throws<KeyNotFoundException>(() => _service.CreateTask(dto));
    }

    [Fact]
    public void CreateTask_WithEmptyTitle_ShouldFail()
    {
        var dto = new CreateTaskDto { Title = "", ProjectId = 1, DueDate = DateTime.UtcNow.AddDays(1) };
        _projectRepoMock.Setup(p => p.Exists(1)).Returns(true);

        Assert.Throws<ArgumentException>(() => _service.CreateTask(dto));
    }
}
