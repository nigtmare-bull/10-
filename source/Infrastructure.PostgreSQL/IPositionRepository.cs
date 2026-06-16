using DirectoryService.Domain.Positions;
using DirectoryService.Domain.Positions.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.PostgreSQL;

public interface IPositionRepository
{
    Task<bool> Exists(string name, CancellationToken ct = default); 
     Task<IEnumerable<Position>> GetManyByIds(IEnumerable<PositionId> ids, CancellationToken ct = default); 
    Task<Position?> GetById(PositionId id, CancellationToken ct = default);
    Task Add(Position position, CancellationToken ct = default);
    Task Update(Position position, CancellationToken ct = default);  

     Task Delete(PositionId id, CancellationToken ct = default); 

    Task DeleteMany(IEnumerable<Position> positions, CancellationToken ct = default);
    
}
