using MediatR;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Queries;

public record GetTaskByIdQuery(Guid Id) : IRequest<TaskItem>;

public class GetTaskByIdQueryHandler : IRequestHandler<GetTaskByIdQuery, TaskItem>
{
    private readonly ITaskRepository _repository;

    public GetTaskByIdQueryHandler(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<TaskItem> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
    {
        return await _repository.GetByIdAsync(request.Id);
    }
}
