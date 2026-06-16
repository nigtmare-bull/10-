namespace DirectoryService.Application.CreatePosition;

public class DeletePositionCommand
{
    public IEnumerable<Guid> Ids { get; set; } = new List<Guid>();
}
