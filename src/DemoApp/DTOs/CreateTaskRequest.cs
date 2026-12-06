using System.ComponentModel.DataAnnotations;
namespace DemoApp.DTOs;
public record CreateTaskRequest([Required] [MinLength(3)] string Title, string? Description, string Status = "Todo");
