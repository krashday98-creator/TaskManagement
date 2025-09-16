using MediatR;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Enums;


namespace TaskManagement.Application.Commands;

public record UpdateTaskCommand(
    Guid Id,
    string Title,
    string AuthorId,
    string AssigneeId,
    string Description,
    Domain.Enums.TaskStatus Status,
    TaskPriority Priority
) : IRequest<Guid>;

public class UpdateTaskCommandHandler : IRequestHandler<UpdateTaskCommand, Guid>
{
    private readonly ITaskRepository _repository;

    public UpdateTaskCommandHandler(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _repository.GetByIdAsync(request.Id);

        task.Title = request.Title;
        task.AuthorId = request.AuthorId;
        task.AssigneeId = request.AssigneeId;
        task.Description = request.Description;
        task.Status = request.Status;
        task.Priority = request.Priority;

        await _repository.UpdateAsync(task);
        return task.Id;
    }
}
