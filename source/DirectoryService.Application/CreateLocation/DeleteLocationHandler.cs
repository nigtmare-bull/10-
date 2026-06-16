using DirectoryService.Domain.LocationsContext.ValueObjects;
using Infrastructure.PostgreSQL;

namespace DirectoryService.Application.CreateLocation;

public sealed class DeleteLocationHandler
{
     private readonly ILocationRepository _repository;

    public DeleteLocationHandler(ILocationRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(DeleteLocationCommand command, CancellationToken ct = default)
    {
        // 1. Получаем локацию по ID
        LocationId locationId = LocationId.Create(command.Id);
        var location = await _repository.GetById(locationId, ct);
        
        if (location == null)
        {

            throw new InvalidOperationException($"Локация с ID {command.Id} не найдена");
        }


        if (!location.LifeTime.IsActive)
        {

            throw new InvalidOperationException($"Локация с ID {command.Id} не найдена");
        }

        // 2. Выполняем мягкое удаление

        location.Delete();
        
        // 3. Сохраняем изменения
        await _repository.Update(location, ct);
        
        return location.Id.Value;
    }
}
