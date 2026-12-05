using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Notification.Dtos;
using Notification.Repositories;
using System.Security.Claims;

namespace Notification.Controllers;

[ApiController]
[Route("api/notifications")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly INotificationRepository _repo;
    private readonly IWebHostEnvironment _env;

    public NotificationsController(INotificationRepository repo, IWebHostEnvironment env)
    {
        _repo = repo; _env = env;
    }

    // GET /api/notifications?page=1&pageSize=10
    [HttpGet]
    public async Task<ActionResult<PagedResult<NotificationDto>>> GetMine(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var clientId = GetClientId();
        if (clientId is null) return Unauthorized(new { message = "Client non identifié." });

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var result = await _repo.GetPagedByClientAsync(clientId.Value, page, pageSize);
        var dtos = result.Items.Select(n =>
            new NotificationDto(n.Id, n.TransactionId, n.Message, n.Type, n.Date, n.Lue)).ToList();

        return Ok(new PagedResult<NotificationDto>(dtos, result.Page, result.PageSize, result.TotalCount));
    }

    // PUT /api/notifications/{id}/lue
    [HttpPut("{id:guid}/lue")]
    public async Task<IActionResult> MarquerLue(Guid id)
    {
        var clientId = GetClientId();
        if (clientId is null) return Unauthorized(new { message = "Client non identifié." });

        return await _repo.MarquerLueAsync(id, clientId.Value) ? NoContent() : NotFound();
    }

    // Identité du client : claim "clientId" si présent, sinon l'Id de l'utilisateur
    private Guid? GetClientId()
    {
        var value = User.FindFirstValue("clientId") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

        // Pratique en développement, avant que la Gateway existe : ?clientId=...
        if (value is null && _env.IsDevelopment())
            value = Request.Query["clientId"].FirstOrDefault();

        return Guid.TryParse(value, out var id) ? id : null;
    }
}