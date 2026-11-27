using System.Data.Common;
using System.Net.Mail;
using System.Net.Sockets;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using SocietyManager.Data;
using SocietyManager.Models;

namespace SocietyManager.Services;

public sealed class ErrorTicketService(
    ApplicationDbContext db,
    UserManager<ApplicationUser> users,
    IEmailSender emailSender,
    ILogger<ErrorTicketService> logger)
{
    public async Task<ErrorTicket?> CreateAsync(
        HttpContext context,
        IExceptionHandlerPathFeature exceptionFeature)
    {
        var exception = exceptionFeature.Error.GetBaseException();
        var organizationId = Guid.TryParse(context.User.FindFirst("organization_id")?.Value, out var parsedId)
            ? parsedId
            : (Guid?)null;
        string? organizationName = null;
        if (organizationId is not null)
        {
            try
            {
                organizationName = await db.Organizations
                    .Where(organization => organization.Id == organizationId)
                    .Select(organization => organization.Name)
                    .FirstOrDefaultAsync(CancellationToken.None);
            }
            catch (DbException exceptionLookingUpOrganization)
            {
                logger.LogError(exceptionLookingUpOrganization, "Could not read organization details while creating an error ticket.");
            }
        }
        var ticketId = Guid.NewGuid();
        var ticket = new ErrorTicket
        {
            Id = ticketId,
            TicketNumber = $"SM-{DateTime.UtcNow:yyyyMMdd}-{ticketId:N}"[..32].ToUpperInvariant(),
            ReporterUserId = context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
            ReporterEmail = context.User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value,
            OrganizationId = organizationId,
            OrganizationName = organizationName,
            Path = Limit(exceptionFeature.Path ?? context.Request.Path, 2000),
            ExceptionType = Limit(exception.GetType().FullName ?? exception.GetType().Name, 300),
            ErrorMessage = Limit(exception.Message, 4000),
            StackTrace = Limit(exception.StackTrace, 12000)
        };

        db.ErrorTickets.Add(ticket);
        try
        {
            await db.SaveChangesAsync(CancellationToken.None);
        }
        catch (DbUpdateException exceptionSaving)
        {
            logger.LogError(exceptionSaving, "Could not save error ticket for request {RequestPath}.", ticket.Path);
            return null;
        }
        catch (DbException exceptionSaving)
        {
            logger.LogError(exceptionSaving, "Could not save error ticket for request {RequestPath}.", ticket.Path);
            return null;
        }

        await NotifySuperDevelopersAsync(ticket);
        return ticket;
    }

    public Task NotifyStatusUpdateAsync(ErrorTicket ticket) =>
        SendEmailAsync(
            ticket.ReporterEmail,
            $"Support ticket {ticket.TicketNumber} updated",
            $"Your support ticket {ticket.TicketNumber} has been updated.\n\n"
                + $"Status: {ticket.Status}\n"
                + (string.IsNullOrWhiteSpace(ticket.StatusMessage) ? "" : $"Update: {ticket.StatusMessage}\n")
                + $"\nOrganization: {ticket.OrganizationName ?? "Not specified"}");

    private async Task NotifySuperDevelopersAsync(ErrorTicket ticket)
    {
        IList<ApplicationUser> developers;
        try
        {
            developers = await users.GetUsersInRoleAsync(PlatformRoleCodes.SuperDeveloper);
        }
        catch (DbException exception)
        {
            logger.LogError(exception, "Could not load SuperDeveloper recipients for error ticket {TicketNumber}.", ticket.TicketNumber);
            return;
        }
        catch (InvalidOperationException exception)
        {
            logger.LogError(exception, "Could not load SuperDeveloper recipients for error ticket {TicketNumber}.", ticket.TicketNumber);
            return;
        }
        var recipients = developers
            .Select(developer => developer.Email)
            .Where(email => !string.IsNullOrWhiteSpace(email))
            .Distinct(StringComparer.OrdinalIgnoreCase);
        var recipientList = recipients.ToList();
        if (recipientList.Count == 0)
        {
            logger.LogWarning("No SuperDeveloper email recipients are configured for error ticket {TicketNumber}.", ticket.TicketNumber);
            return;
        }
        var body = $"A new application error ticket was created.\n\n"
            + $"Ticket: {ticket.TicketNumber}\n"
            + $"Organization: {ticket.OrganizationName ?? "Not specified"}\n"
            + $"Reported by: {ticket.ReporterEmail ?? "Anonymous"}\n"
            + $"Path: {ticket.Path}\n"
            + $"Error: {ticket.ExceptionType}\n"
            + $"Message: {ticket.ErrorMessage}\n\n"
            + "Sign in as a SuperDeveloper to review the ticket.";

        foreach (var recipient in recipientList)
            await SendEmailAsync(recipient, $"New application error {ticket.TicketNumber}", body);
    }

    private async Task SendEmailAsync(string? recipient, string subject, string body)
    {
        if (string.IsNullOrWhiteSpace(recipient))
        {
            logger.LogWarning("Cannot send email notification because the recipient address is missing.");
            return;
        }

        if (!emailSender.IsConfigured)
        {
            logger.LogWarning("Email notification to {Recipient} was not sent because SMTP settings are incomplete.", recipient);
            return;
        }

        try
        {
            await emailSender.SendAsync(recipient, subject, body, CancellationToken.None);
        }
        catch (Exception exception) when (exception is SmtpException
                                          or InvalidOperationException
                                          or FormatException
                                          or SocketException
                                          or DbException)
        {
            logger.LogError(exception, "Email notification to {Recipient} could not be sent.", recipient);
        }
    }

    private static string Limit(string? value, int maximumLength)
    {
        if (string.IsNullOrEmpty(value))
            return "";
        return value.Length <= maximumLength ? value : value[..maximumLength];
    }
}
