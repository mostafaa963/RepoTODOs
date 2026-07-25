using Application.Common.Interfaces;
using MediatR;

namespace Application.Todos.Commands.DeleteTodo;

public record DeleteTodoCommand(int Id) : IRequest<bool>;

public class DeleteTodoCommandHandler : IRequestHandler<DeleteTodoCommand, bool>
{
    private readonly ITodoRepository _repository;

    public DeleteTodoCommandHandler(ITodoRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteTodoCommand request, CancellationToken cancellationToken)
    {
        var todo = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (todo == null)
        {
            return false;
        }

        _repository.Delete(todo);
        await _repository.SaveChangesAsync(cancellationToken);

        return true;
    }
}
