using Domain.Entities;

namespace Application.Common.Interfaces;

public interface ITodoRepository
{
    Task<Todo?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Todo>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Todo todo, CancellationToken cancellationToken = default);
    void Update(Todo todo);
    void Delete(Todo todo);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
