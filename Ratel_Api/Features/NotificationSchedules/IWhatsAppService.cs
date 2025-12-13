namespace Ratel_Api.Features.NotificationSchedules
{
    public interface IWhatsAppService
    {
        Task<bool> SendMessageAsync(string PhoneNumber, string message,CancellationToken ct);
    }
}
