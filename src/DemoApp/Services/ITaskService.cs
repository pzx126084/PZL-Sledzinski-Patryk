using DemoApp.DTOs;
namespace DemoApp.Services;
public interface ITaskService
{
    IEnumerable<TaskResponse> GetAll(string? status);
    TaskResponse? GetById(int id);
    TaskResponse Create(CreateTaskRequest request);
    bool Update(int id, CreateTaskRequest request);
    bool Delete(int id);
}
