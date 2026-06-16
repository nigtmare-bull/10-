using DirectoryService.Domain.DepartmentsContext;
using DirectoryService.Domain.DepartmentsContext.ValueObjects;

namespace Infrastructure.PostgreSQL;

public interface IDepartmentRepository
{
     Task<Department?> GetById(DepartmentId id, CancellationToken ct = default);
    Task Add(Department department, CancellationToken ct = default);
    Task Update(Department department, CancellationToken ct = default);
    Task Delete(Department department, CancellationToken ct = default);
}
