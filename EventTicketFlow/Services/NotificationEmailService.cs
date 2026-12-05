using System.Globalization;
using System.Text.Encodings.Web;
using EventTicketFlow.Models;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace EventTicketFlow.Services;

public class NotificationEmailService(IEmailSender sender, ILogger<NotificationEmailService> logger)
{
    public async Task SendBestEffortAsync(string email, string subject, string body)
    {
        try
        {
            await sender.SendEmailAsync(email, subject, body);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unable to send notification. Subject: {Subject}", subject);
        }
    }

    public Task SendPasswordChangedAsync(string email) => SendBestEffortAsync(
        email,
        "Your Event Ticket Flow password was changed",
        "<p>Your password was changed successfully.</p><p>If you did not make this change, reset your password immediately and contact support.</p>");

    public async Task SendPurchaseEmailAsync(string email, PurchasedTicket ticket)
    {
        if (ticket.Id <= 0 || ticket.Quantity <= 0 || ticket.TicketType?.Event == null)
        {
            throw new ArgumentException("A saved order with saved tickets and event details is required.", nameof(ticket));
        }

        await sender.SendEmailAsync(email, $"Ticket Confirmation #{ticket.Id}",
        $"""
        <h2>Thank You for Your Purchase!</h2>
        <p>Your tickets have been successfully reserved.</p>
        <h3>Order Details</h3>
        <ul>
        <li><strong>Event:</strong> {HtmlEncoder.Default.Encode(ticket.TicketType.Event.EventName)}</li>
        <li><strong>Quantity:</strong> {ticket.Quantity}</li>
        <li><strong>VIP Access:</strong> {(ticket.IsVip ? "Yes" : "No")}</li>
        <li><strong>Fast Track:</strong> {(ticket.IsFastTrack ? "Yes" : "No")}</li>
        <li><strong>Total Paid:</strong> {ticket.TotalCost.ToString("C")}</li>
        <li><strong>Confirmation Number:</strong> {ticket.CheckinUUID}</li>
        </ul>
        <p>Please keep this email for your records.</p>
        <p>When arriving at the event, provide the email address or confirmation number shown above to event staff.</p>
        """);
    }
}