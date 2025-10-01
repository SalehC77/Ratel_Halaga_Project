namespace Ratel_Api.Interfaces
{
    public interface IWhatsAppService
    {
        Task<bool> SendMessageAsync(string PhoneNumber, string message,CancellationToken ct);
    }
}
