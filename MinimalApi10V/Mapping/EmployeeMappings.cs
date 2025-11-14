using MinimalApi10V.Entities;
using MinimalApi10V.GRPC;

public static class EmployeeMappings
{
    // Entity → gRPC
    public static EmployeeDto ToGrpc(this Employee e)
    {
        return new EmployeeDto
        {
            Id = e.Id,
            FirstName = e.FirstName,
            LastName = e.LastName,
            Email = e.Email,
            Position = e.Position,
            Salary = (double)e.Salary
        };
    }

    // gRPC → Entity
    public static Employee ToEntity(this EmployeeDto dto)
    {
        return new Employee(
            dto.FirstName,
            dto.LastName,
            dto.Email,
            dto.Position,
            (decimal)dto.Salary
        );
    }
}