using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Web.Models;

namespace Portfolio.Web.Controllers.Admin;

public class MessagesController(PortfolioDbContext db, TimeProvider clock) : AdminController
{
    [HttpGet]
    public Task<MessageDto[]> List(CancellationToken cancellation, bool archived = false) =>
        db.Messages.AsNoTracking()
            .Where(m => m.IsArchived == archived)
            .OrderByDescending(m => m.ReceivedUtc)
            .Take(200)
            .Select(m => new MessageDto(m.Id, m.Name, m.Email, m.Body, m.ReceivedUtc, m.ReadUtc != null, m.IsArchived))
            .ToArrayAsync(cancellation);

    [HttpPut("{id:int}/read")]
    public async Task<IActionResult> SetRead(int id, [FromBody] bool isRead, CancellationToken cancellation)
    {
        DateTime? readAt = isRead ? clock.GetUtcNow().UtcDateTime : null;
        var found = await db.Messages.Where(m => m.Id == id)
            .ExecuteUpdateAsync(set => set.SetProperty(m => m.ReadUtc, readAt), cancellation);
        return found == 0 ? NotFound() : NoContent();
    }

    [HttpPut("{id:int}/archived")]
    public async Task<IActionResult> SetArchived(int id, [FromBody] bool isArchived, CancellationToken cancellation)
    {
        var found = await db.Messages.Where(m => m.Id == id)
            .ExecuteUpdateAsync(set => set.SetProperty(m => m.IsArchived, isArchived), cancellation);
        return found == 0 ? NotFound() : NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellation)
    {
        var found = await db.Messages.Where(m => m.Id == id).ExecuteDeleteAsync(cancellation);
        return found == 0 ? NotFound() : NoContent();
    }
}
