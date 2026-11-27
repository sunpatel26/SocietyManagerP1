using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocietyManager.Data;
using SocietyManager.Models;
using SocietyManager.Services;

namespace SocietyManager.Controllers;

[Authorize(Roles = PlatformRoleCodes.SuperDeveloper)]
public sealed class ErrorTicketsController(ApplicationDbContext db, ErrorTicketService errorTickets) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? status)
    {
        if (!string.IsNullOrWhiteSpace(status) && !ErrorTicketStatuses.All.Contains(status, StringComparer.Ordinal))
            return BadRequest("Select a valid ticket status.");

        var query = db.ErrorTickets.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(ticket => ticket.Status == status);

        return View(new ErrorTicketsIndexModel(
            await query.OrderBy(ticket => ticket.Status == ErrorTicketStatuses.Resolved)
                .ThenByDescending(ticket => ticket.CreatedOn)
                .Take(500)
                .ToListAsync(),
            status));
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var ticket = await db.ErrorTickets.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        return ticket is null ? NotFound() : View(ticket);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(Guid id, string status, string? statusMessage)
    {
        if (!ErrorTicketStatuses.All.Contains(status, StringComparer.Ordinal))
            return BadRequest("Select a valid ticket status.");
        if (statusMessage?.Length > 2000)
            return BadRequest("The reporter update must be 2000 characters or fewer.");

        var ticket = await db.ErrorTickets.FirstOrDefaultAsync(item => item.Id == id);
        if (ticket is null) return NotFound();

        var normalizedMessage = string.IsNullOrWhiteSpace(statusMessage) ? null : statusMessage.Trim();
        var shouldNotifyReporter = ticket.Status != status || ticket.StatusMessage != normalizedMessage;
        ticket.Status = status;
        ticket.StatusMessage = normalizedMessage;
        ticket.UpdatedByUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        ticket.UpdatedOn = DateTime.UtcNow;
        await db.SaveChangesAsync();

        if (shouldNotifyReporter)
            await errorTickets.NotifyStatusUpdateAsync(ticket);
        TempData["Message"] = $"Ticket {ticket.TicketNumber} updated.";
        return RedirectToAction(nameof(Details), new { id });
    }
}

public sealed record ErrorTicketsIndexModel(IReadOnlyList<ErrorTicket> Tickets, string? Status);
