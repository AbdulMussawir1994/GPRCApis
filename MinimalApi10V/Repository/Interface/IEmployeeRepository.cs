using MinimalApi10V.Entities;

namespace MinimalApi10V.Repository.Interface;

public interface IEmployeeRepository
{
    Task<Employee?> GetByIdAsync(long id, CancellationToken ct = default);
    Task<(IReadOnlyList<Employee> Items, long Total)> GetPagedAsync(int page, int pageSize, string? filter, CancellationToken ct = default);
    Task<Employee> CreateAsync(Employee entity, CancellationToken ct = default);
    Task<Employee?> UpdateAsync(Employee entity, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
}
