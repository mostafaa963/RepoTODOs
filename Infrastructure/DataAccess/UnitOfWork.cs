using Application.Common.Interfaces;
using  Infrastructure.DataAccess.Repositories;
namespace Infrastructure.DataAccess;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private ITodoRepository _todos;

    public UnitOfWork(ITodoRepository todos,AppDbContext context)
    {
        _todos = todos;
        _context = context;
    }

   

    public ITodoRepository Todos => _todos ??= new TodoRepository(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}