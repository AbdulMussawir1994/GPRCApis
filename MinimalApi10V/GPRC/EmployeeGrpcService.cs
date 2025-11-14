using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MinimalApi10V.GRPC;
using MinimalApi10V.Repository.Interface;

namespace MinimalApi10V.GPRC;

public class EmployeeGrpcServiceImpl : EmployeeGrpcService.EmployeeGrpcServiceBase
{
    private readonly IEmployeeRepository _repo;

    public EmployeeGrpcServiceImpl(IEmployeeRepository repo)
    {
        _repo = repo;
    }

    public override async Task<EmployeeDto> GetById(GetByIdRequest request, ServerCallContext context)
    {
        var entity = await _repo.GetByIdAsync(request.Id, context.CancellationToken);

        if (entity is null)
            throw new RpcException(new Status(StatusCode.NotFound, "Employee not found"));

        return entity.ToGrpc(); // ← FAST MAPPING
    }

    public override async Task<PagedEmployees> GetList(GetListRequest request, ServerCallContext context)
    {
        // Prevalidation (fast integer checks)
        var page = request.Page > 0 ? request.Page : 1;
        var size = request.PageSize > 0 ? request.PageSize : 20;

        // Repository returns tuple (IReadOnlyList<Employee>, int total)
        var (items, total) = await _repo.GetPagedAsync(page, size, request.Filter, context.CancellationToken);

        // Allocate once
        var response = new PagedEmployees
        {
            Total = total,
            Page = page,
            PageSize = size
        };

        // Avoid LINQ — use fast foreach
        foreach (var item in items)
        {
            response.Items.Add(item.ToGrpc());
        }

        return response;
    }

    public override async Task<EmployeeDto> Create(CreateRequest request, ServerCallContext context)
    {
        // Convert gRPC DTO → EF Entity (very fast)
        var entity = request.Employee.ToEntity();

        var created = await _repo.CreateAsync(entity, context.CancellationToken);

        return created.ToGrpc();
    }

    public override async Task<EmployeeDto> Update(UpdateRequest request, ServerCallContext context)
    {
        var dto = request.Employee;

        var existing = await _repo.GetByIdAsync(dto.Id, context.CancellationToken);

        if (existing is null)
            throw new RpcException(new Status(StatusCode.NotFound, "Employee not found"));

        // Apply changes — avoids full new object allocation
        existing.Update(
            dto.FirstName,
            dto.LastName,
            dto.Email,
            dto.Position,
            (decimal)dto.Salary
        );

        var updated = await _repo.UpdateAsync(existing, context.CancellationToken);

        return updated?.ToGrpc();
    }

    public override async Task<Empty> Delete(DeleteRequest request, ServerCallContext context)
    {
        await _repo.DeleteAsync(request.Id, context.CancellationToken);
        return new Empty(); // simple object, zero cost
    }
}