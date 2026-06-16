using DirectoryService.Domain.Positions.ValueObjects;
using Infrastructure.PostgreSQL;

namespace DirectoryService.Application.CreatePosition;

public sealed class DeletePositionHandler
{
     private readonly IPositionRepository _repository;

    public DeletePositionHandler(IPositionRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Guid>> Handle(DeletePositionCommand command, CancellationToken ct = default)
    {
        
        var positionIds = command.Ids.Select(id => PositionId.Create(id)).ToList();
        
      
        var positions = await _repository.GetManyByIds(positionIds, ct);
        var positionsList = positions.ToList();
        
        
        if (positionsList.Count != positionIds.Count)
        {
            var foundIds = positionsList.Select(p => p.Id.Value);
            var notFoundIds = positionIds.Select(id => id.Value).Except(foundIds);
            throw new InvalidOperationException($"Должности не найдены: {string.Join(", ", notFoundIds)}");
        }
        
       
        foreach (var position in positionsList)
        {
            position.Delete();
        }
        
        
        foreach (var position in positionsList)
        {
            await _repository.Update(position, ct);
        }
        
        return positionsList.Select(p => p.Id.Value);
    }
}
