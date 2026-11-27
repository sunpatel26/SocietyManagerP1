namespace SocietyManager.Models;

public class ErrorViewModel
{
    public string? RequestId { get; set; }

    public string? TicketNumber { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
