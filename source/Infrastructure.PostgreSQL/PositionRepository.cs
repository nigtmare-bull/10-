using DirectoryService.Domain.Positions;
using DirectoryService.Domain.Positions.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.PostgreSQL;

public sealed class PositionRepository : IPositionRepository
{
    private readonly ApplicationDbContext _context;

    public PositionRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Exists(string name, CancellationToken ct = default)
    {
        PositionName positionName = PositionName.Create(name);
        return await _context.Positions.AnyAsync(p => p.Name == positionName, ct);
    }

    public async Task<Position?> GetById(PositionId id, CancellationToken ct = default)
    {
        return await _context.Positions.FirstOrDefaultAsync(p => p.Id == id, ct);
    }


    public async Task<IEnumerable<Position>> GetManyByIds(IEnumerable<PositionId> ids, CancellationToken ct = default)
    {
        return await _context.Positions
            .Where(p => ids.Contains(p.Id))
            .ToListAsync(ct);
    }

    public async Task Add(Position position, CancellationToken ct = default)
    {
        await _context.Positions.AddAsync(position, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task Update(Position position, CancellationToken ct = default)
    {
        _context.Positions.Update(position);
        await _context.SaveChangesAsync(ct);
    }

     public async Task Delete(PositionId id, CancellationToken ct = default)  
    {
        var position = await GetById(id, ct);
        if (position != null)
        {
            _context.Positions.Remove(position);
            await _context.SaveChangesAsync(ct);
        }
    }

  public async Task DeleteMany(IEnumerable<Position> positions, CancellationToken ct = default)
    {
           
        foreach (var position in positions)
        {
            if (!position.LifeTime.IsActive)
            {
                throw new InvalidOperationException(
                    $"Должность с ID {position.Id.Value} уже удалена или неактивна. Удаление отменено."
                );
            }
        }

        foreach (var position in positions)
        {         
            position.Delete();
        }
         await _context.SaveChangesAsync(ct);
    }
    
    public async Task<IEnumerable<Position>> GetAll(CancellationToken ct = default)
    {
        return await _context.Positions.ToListAsync(ct);
    }
}
