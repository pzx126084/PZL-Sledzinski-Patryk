using TaskManager.Api.Data;
using TaskManager.Api.Domain.Entities;

namespace TaskManager.Api.Repositories;

public class EfTaskRepository(AppDbContext db) : ITaskRepository
{
    public TaskItem? GetById(int id) => db.Tasks.FirstOrDefault(t => t.Id == id);
    public IEnumerable<TaskItem> GetAll() => db.Tasks.ToList();

    public void Add(TaskItem task)
    {
        db.Tasks.Add(task);
        db.SaveChanges();
    }

    public void Update(TaskItem task)
    {
        db.Tasks.Update(task);
        db.SaveChanges();
    }

    public void Delete(int id)
    {
        var existing = db.Tasks.FirstOrDefault(t => t.Id == id);
        if (existing is null) return;
        db.Tasks.Remove(existing);
        db.SaveChanges();
    }
}

public class EfProjectRepository(AppDbContext db) : IProjectRepository
{
    public bool Exists(int id) => db.Projects.Any(p => p.Id == id);
}
