using Microsoft.EntityFrameworkCore;
using MinimalApi10V.DataContext;
using MinimalApi10V.Entities;
using MinimalApi10V.Repository.Interface;

namespace MinimalApi10V.Repository.Services;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _db;
    // compiled queries for frequently-run queries

    private static readonly Func<AppDbContext, long, CancellationToken, Task<Employee?>> _compiledGetById =
        EF.CompileAsyncQuery((AppDbContext ctx, long id, CancellationToken ct) =>
            ctx.Employees.AsNoTracking().FirstOrDefault(e => e.Id == id));

    public EmployeeRepository(AppDbContext db) { _db = db; }

    public async Task<Employee?> GetByIdAsync(long id, CancellationToken ct = default)
        => await _compiledGetById(_db, id, ct);

    public async Task<(IReadOnlyList<Employee> Items, long Total)> GetPagedAsync(int page, int pageSize, string? filter, CancellationToken ct = default)
    {
        var query = _db.Employees.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(filter))
            query = query.Where(e => EF.Functions.Like(e.FirstName, $"%{filter}%") || EF.Functions.Like(e.LastName, $"%{filter}%") || EF.Functions.Like(e.Email, $"%{filter}%"));

        var total = await query.LongCountAsync(ct);
        var items = await query
            .OrderBy(e => e.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
        return (items, total);
    }

    public async Task<Employee> CreateAsync(Employee entity, CancellationToken ct = default)
    {
        await _db.AddAsync(entity, ct);
        await _db.SaveChangesAsync(ct);
        return entity;
    }

    public async Task<Employee?> UpdateAsync(Employee entity, CancellationToken ct = default)
    {
        _db.Update(entity);
        await _db.SaveChangesAsync(ct);
        return entity;
    }

    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        var e = await _db.Employees.FindAsync(new object[] { id }, ct);
        if (e is null) return;
        _db.Remove(e);
        await _db.SaveChangesAsync(ct);
    }
}
