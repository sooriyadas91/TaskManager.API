using MediatR;
using TaskManager.Application.Common.Exceptions;
using TaskManager.Application.Interfaces;

namespace TaskManager.Application.Task.Commands;

public class DeleteTaskCommand : IRequest<bool>
{
    public int Id { get; set; }

}
public class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand, bool>
{
    private readonly ITaskRepository _repository;

    public DeleteTaskCommandHandler(ITaskRepository repository)
    {
        _repository = repository;
    }


    public async Task<bool> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var existingTask = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (existingTask == null)
            {
                throw new NotFoundException($"Task with ID {request.Id} not found.");
            }

            _repository.Delete(existingTask);
            await _repository.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception($"An error occurred while deleting the task. - {ex.Message}");
        }
    }
}
