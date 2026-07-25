using Application.Common.Interfaces;
using FluentValidation;
using MediatR;

namespace Application.Todos.Commands.UpdateTodo;

public record UpdateTodoCommand(int Id, string Title, string? Description, bool IsCompleted) : IRequest<bool>;

public class UpdateTodoCommandValidator : AbstractValidator<UpdateTodoCommand>
{
    public UpdateTodoCommandValidator()
    {
        RuleFor(v => v.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(100).WithMessage("Title must not exceed 100 characters.");
    }
}

public class UpdateTodoCommandHandler : IRequestHandler<UpdateTodoCommand, bool>
{
    private readonly ITodoRepository _repository;

    public UpdateTodoCommandHandler(ITodoRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(UpdateTodoCommand request, CancellationToken cancellationToken)
    {
        var todo = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (todo == null)
        {
            return false;
        }

        todo.Title = request.Title;
        todo.Description = request.Description;

        if (request.IsCompleted && !todo.IsCompleted)
        {
            todo.CompletedAt = DateTime.UtcNow;
        }
        else if (!request.IsCompleted)
        {
            todo.CompletedAt = null;
        }
        todo.IsCompleted = request.IsCompleted;

        _repository.Update(todo);
        await _repository.SaveChangesAsync(cancellationToken);

        return true;
    }
}
