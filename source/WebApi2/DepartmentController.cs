using DirectoryService.Application;
using Microsoft.AspNetCore.Mvc;

namespace WebApi2;

[ApiController]
[Route("api/departments")]
public class DepartmentController : ControllerBase
{
    [HttpDelete("{id:guid}")]
    public async Task<IResult> Delete(
        [FromRoute] Guid id,
        [FromServices] DeleteDepartmentHandler handler,
        CancellationToken ct)
    {
        try
        {
            var command = new DeleteDepartmentCommand
            {
                Id = id
            };

            var result = await handler.Handle(command, ct);
            return Results.Ok(new { message = "Отдел успешно удален", id = result });
        }
        catch (ArgumentException ex)
        {
            return Results.BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Results.NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return Results.Problem($"Внутренняя ошибка: {ex.Message}");
        }
    }
}