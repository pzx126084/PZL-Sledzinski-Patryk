using TaskManager.Api.Domain.Entities;

namespace TaskManager.Api.Repositories;

public interface ITaskRepository
{
    TaskItem? GetById(int id);
    IEnumerable<TaskItem> GetAll();
    void Add(TaskItem task);
    void Update(TaskItem task);
    void Delete(int id);
}

public interface IProjectRepository
{
    bool Exists(int id);
}
