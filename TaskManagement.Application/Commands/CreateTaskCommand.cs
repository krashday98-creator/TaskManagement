using MediatR;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Commands;

public record CreateTaskCommand(
    string Title,
    string AuthorId,
    string AssigneeId,
    string Description
) : IRequest<Guid>;

public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, Guid>
{
    private readonly ITaskRepository _repository;

    public CreateTaskCommandHandler(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            AuthorId = request.AuthorId,
            AssigneeId = request.AssigneeId,
            Description = request.Description,
            Status = Domain.Enums.TaskStatus.New,
            Priority = TaskPriority.Medium,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(task);
        return task.Id;
    }
}
