using Application.Common.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.DataAccess.Repositories;

public class TodoRepository : ITodoRepository
{
    private readonly AppDbContext _context;

    public TodoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Todo?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Todos.FindAsync(new object?[] { id }, cancellationToken);
    }

    public async Task<IEnumerable<Todo>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Todos.ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Todo todo, CancellationToken cancellationToken = default)
    {
        await _context.Todos.AddAsync(todo, cancellationToken);
    }

    public void Update(Todo todo)
    {
        _context.Todos.Update(todo);
    }

    public void Delete(Todo todo)
    {
        _context.Todos.Remove(todo);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
