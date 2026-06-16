using DirectoryService.Domain.DepartmentsContext.ValueObjects;
using Infrastructure.PostgreSQL;

namespace DirectoryService.Application;

public sealed class DeleteDepartmentHandler
{
    private readonly IDepartmentRepository _repository;

    public DeleteDepartmentHandler(IDepartmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(DeleteDepartmentCommand command, CancellationToken ct = default)
    {
        // 1. Получаем отдел по ID
        DepartmentId departmentId = DepartmentId.Create(command.Id);
        var department = await _repository.GetById(departmentId, ct);
        
        if (department == null)
        {

            throw new InvalidOperationException($"Отдел с ID {command.Id} не найден");
        }


        if (!department.LifeTime.IsActive)
        {

            throw new InvalidOperationException($"Отдел с ID {command.Id} не найден");
        }

        // 2. Выполняем мягкое удаление

        department.Delete();
        
        // 3. Сохраняем изменения
        await _repository.Update(department, ct);
        
        return department.Id.Value;
    }
}
