using System.Net;
using System.Net.Mail;
using HotelBooking.API.Common.Abstractions;

namespace HotelBooking.API.Services.NotificationServices;

public sealed class EmailNotificationService : INotificationService
{
    private readonly IConfiguration _config;
    private readonly ILogger<EmailNotificationService> _logger;
    private readonly IDateTimeProvider _dateTime;

    public EmailNotificationService(
        IConfiguration config,
        ILogger<EmailNotificationService> logger,
        IDateTimeProvider dateTime)
    {
        _config = config;
        _logger = logger;
        _dateTime = dateTime;
    }

    public async Task SendBookingCreatedAsync(BookingNotification notification)
    {
        var subject = $"Booking Confirmation — #{notification.BookingId}";
        var body = BuildBookingCreatedBody(notification);

        await SendEmailAsync(notification.GuestEmail, subject, body);

        _logger.LogInformation(
            "Booking created notification sent for Booking #{BookingId} to {Email}",
            notification.BookingId,
            notification.GuestEmail);
    }

    public async Task SendPaymentSuccessfulAsync(BookingNotification notification)
    {
        var subject = $"Payment Confirmed — Booking #{notification.BookingId}";
        var body = BuildPaymentSuccessBody(notification);

        await SendEmailAsync(notification.GuestEmail, subject, body);

        _logger.LogInformation(
            "Payment success notification sent for Booking #{BookingId} to {Email}",
            notification.BookingId,
            notification.GuestEmail);
    }

    public async Task SendBookingCancelledAsync(BookingNotification notification)
    {
        var subject = $"Booking Cancelled — #{notification.BookingId}";
        var body = BuildBookingCancelledBody(notification);

        await SendEmailAsync(notification.GuestEmail, subject, body);

        _logger.LogInformation(
            "Booking cancelled notification sent for Booking #{BookingId} to {Email}",
            notification.BookingId,
            notification.GuestEmail);
    }

    private async Task SendEmailAsync(string to, string subject, string htmlBody)
    {
        var smtpHost = _config["Smtp:Host"];
        var smtpPortStr = _config["Smtp:Port"];
        var smtpUser = _config["Smtp:Username"];
        var smtpPass = _config["Smtp:Password"];
        var fromEmail = _config["Smtp:FromEmail"] ?? "reservations@maxandrea.com";
        var fromName = _config["Smtp:FromName"] ?? "Maxandrea Hotel";

        if (string.IsNullOrEmpty(smtpHost) || string.IsNullOrEmpty(smtpPortStr))
        {
            _logger.LogWarning(
                "SMTP not configured. Skipping email to {To}: {Subject}",
                to,
                subject);
            return;
        }

        if (string.IsNullOrEmpty(to))
        {
            _logger.LogWarning(
                "No recipient email for notification: {Subject}",
                subject);
            return;
        }

        try
        {
            var port = int.Parse(smtpPortStr);
            using var client = new SmtpClient(smtpHost, port)
            {
                EnableSsl = true,
                Credentials = !string.IsNullOrEmpty(smtpUser)
                    ? new NetworkCredential(smtpUser, smtpPass)
                    : null
            };

            var message = new MailMessage
            {
                From = new MailAddress(fromEmail, fromName),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            };
            message.To.Add(to);

            await client.SendMailAsync(message);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to send email to {To}: {Subject}",
                to,
                subject);
        }
    }

    private static string BuildBookingCreatedBody(BookingNotification n)
    {
        return $"""
        <html>
        <body style="font-family: 'Segoe UI', sans-serif; color: #2B241F; max-width: 600px; margin: 0 auto;">
            <div style="background: #7A2E3A; padding: 24px; text-align: center;">
                <h1 style="color: #fff; margin: 0; font-size: 22px;">Maxandrea Hotel</h1>
            </div>
            <div style="padding: 32px 24px;">
                <h2 style="color: #7A2E3A; margin-top: 0;">Booking Confirmed</h2>
                <p>Dear {n.GuestName},</p>
                <p>Thank you for your reservation! Here are your booking details:</p>
                <table style="width: 100%; border-collapse: collapse; margin: 20px 0;">
                    <tr><td style="padding: 8px 0; color: #666;">Booking Reference</td><td style="padding: 8px 0; font-weight: 600;">#{n.BookingId}</td></tr>
                    <tr><td style="padding: 8px 0; color: #666;">Room</td><td style="padding: 8px 0; font-weight: 600;">{n.RoomName}</td></tr>
                    <tr><td style="padding: 8px 0; color: #666;">Check-in</td><td style="padding: 8px 0; font-weight: 600;">{n.CheckIn:MMMM dd, yyyy}</td></tr>
                    <tr><td style="padding: 8px 0; color: #666;">Check-out</td><td style="padding: 8px 0; font-weight: 600;">{n.CheckOut:MMMM dd, yyyy}</td></tr>
                    <tr><td style="padding: 8px 0; color: #666;">Total</td><td style="padding: 8px 0; font-weight: 600;">₱{n.TotalPrice:N2}</td></tr>
                </table>
                <p>If you have any questions, feel free to contact us at <a href="mailto:reservations@maxandrea.com">reservations@maxandrea.com</a> or call (088) 857-2244.</p>
                <p style="margin-top: 24px; color: #999; font-size: 12px;">Maxandrea Hotel — J.R. Borja cor. Aguinaldo St., Cagayan de Oro City</p>
            </div>
        </body>
        </html>
        """;
    }

    private static string BuildPaymentSuccessBody(BookingNotification n)
    {
        return $"""
        <html>
        <body style="font-family: 'Segoe UI', sans-serif; color: #2B241F; max-width: 600px; margin: 0 auto;">
            <div style="background: #7A2E3A; padding: 24px; text-align: center;">
                <h1 style="color: #fff; margin: 0; font-size: 22px;">Maxandrea Hotel</h1>
            </div>
            <div style="padding: 32px 24px;">
                <h2 style="color: #16a34a; margin-top: 0;">Payment Confirmed</h2>
                <p>Dear {n.GuestName},</p>
                <p>Your payment for Booking #{n.BookingId} has been successfully processed.</p>
                <table style="width: 100%; border-collapse: collapse; margin: 20px 0;">
                    <tr><td style="padding: 8px 0; color: #666;">Booking Reference</td><td style="padding: 8px 0; font-weight: 600;">#{n.BookingId}</td></tr>
                    <tr><td style="padding: 8px 0; color: #666;">Room</td><td style="padding: 8px 0; font-weight: 600;">{n.RoomName}</td></tr>
                    <tr><td style="padding: 8px 0; color: #666;">Amount Paid</td><td style="padding: 8px 0; font-weight: 600;">₱{n.TotalPrice:N2}</td></tr>
                    <tr><td style="padding: 8px 0; color: #666;">Check-in</td><td style="padding: 8px 0; font-weight: 600;">{n.CheckIn:MMMM dd, yyyy}</td></tr>
                    <tr><td style="padding: 8px 0; color: #666;">Check-out</td><td style="padding: 8px 0; font-weight: 600;">{n.CheckOut:MMMM dd, yyyy}</td></tr>
                </table>
                <p>Your reservation is now confirmed. We look forward to welcoming you!</p>
                <p style="margin-top: 24px; color: #999; font-size: 12px;">Maxandrea Hotel — J.R. Borja cor. Aguinaldo St., Cagayan de Oro City</p>
            </div>
        </body>
        </html>
        """;
    }

    private static string BuildBookingCancelledBody(BookingNotification n)
    {
        return $"""
        <html>
        <body style="font-family: 'Segoe UI', sans-serif; color: #2B241F; max-width: 600px; margin: 0 auto;">
            <div style="background: #7A2E3A; padding: 24px; text-align: center;">
                <h1 style="color: #fff; margin: 0; font-size: 22px;">Maxandrea Hotel</h1>
            </div>
            <div style="padding: 32px 24px;">
                <h2 style="color: #dc2626; margin-top: 0;">Booking Cancelled</h2>
                <p>Dear {n.GuestName},</p>
                <p>Your booking #{n.BookingId} for <strong>{n.RoomName}</strong> has been cancelled.</p>
                <table style="width: 100%; border-collapse: collapse; margin: 20px 0;">
                    <tr><td style="padding: 8px 0; color: #666;">Booking Reference</td><td style="padding: 8px 0; font-weight: 600;">#{n.BookingId}</td></tr>
                    <tr><td style="padding: 8px 0; color: #666;">Room</td><td style="padding: 8px 0; font-weight: 600;">{n.RoomName}</td></tr>
                    <tr><td style="padding: 8px 0; color: #666;">Original Check-in</td><td style="padding: 8px 0; font-weight: 600;">{n.CheckIn:MMMM dd, yyyy}</td></tr>
                    <tr><td style="padding: 8px 0; color: #666;">Original Check-out</td><td style="padding: 8px 0; font-weight: 600;">{n.CheckOut:MMMM dd, yyyy}</td></tr>
                </table>
                <p>If you did not request this cancellation, please contact us immediately at <a href="mailto:reservations@maxandrea.com">reservations@maxandrea.com</a> or call (088) 857-2244.</p>
                <p style="margin-top: 24px; color: #999; font-size: 12px;">Maxandrea Hotel — J.R. Borja cor. Aguinaldo St., Cagayan de Oro City</p>
            </div>
        </body>
        </html>
        """;
    }
}
