namespace  Application.Common.Interfaces;

public interface IUnitOfWork
{
    ITodoRepository Todos { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}