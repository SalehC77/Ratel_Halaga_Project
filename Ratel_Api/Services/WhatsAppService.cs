using Ratel_Api.Interfaces;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Ratel_Api.Services
{
    public class WhatsAppService : IWhatsAppService
    {
        private readonly ILogger<WhatsAppService> _logger;
        private readonly HttpClient _httpClient;
        private readonly string _whatsAppApiUrl= "https://graph.facebook.com/v19.0/YOUR_PHONE_NUMBER_ID/messages";
        private readonly string _accessToken= "YOUR_WHATSAPP_TOKEN";


        public WhatsAppService(IConfiguration configuration, ILogger<WhatsAppService> logger, HttpClient httpClient)
        {
            _logger = logger;
            _httpClient = httpClient;
        }
        public Task<bool> SendMessageAsync(string PhoneNumber, string message, CancellationToken ct)
        {
            var payload = new
            {
                messaging_product = "whatsapp",
                to = PhoneNumber,
                type = "ammar is coming very soon so wait me to show who am i",
                text = new
                {
                    body = message
                }
            };
            var request = new HttpRequestMessage(HttpMethod.Post, _whatsAppApiUrl);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
            request.Content = new StringContent(JsonSerializer.Serialize(payload), System.Text.Encoding.UTF8, "application/json");
            return _httpClient.SendAsync(request, ct).ContinueWith(task =>
            {
                if (task.IsCompletedSuccessfully)
                {
                    var response = task.Result;
                    if (response.IsSuccessStatusCode)
                    {
                        _logger.LogInformation("WhatsApp message sent successfully to {PhoneNumber}", PhoneNumber);
                        return true;
                    }
                    else
                    {
                        _logger.LogError("Failed to send WhatsApp message to {PhoneNumber}. Status Code: {StatusCode}", PhoneNumber, response.StatusCode);
                        return false;
                    }
                }
                else
                {
                    _logger.LogError(task.Exception, "Exception occurred while sending WhatsApp message to {PhoneNumber}", PhoneNumber);
                    return false;
                }
            }, ct);

        }
    }
}
