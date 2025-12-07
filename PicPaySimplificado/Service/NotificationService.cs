using PicPaySimplificado.Models;
using PicPaySimplificado.Models.Request.Notification;
using PicPaySimplificado.Service.Interface;

namespace PicPaySimplificado.Service
{
    public class NotificationService : INotificationService
    {
        private readonly HttpClient _httpClient;

        public NotificationService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> SendNotificationAsync(WalletEntity user, string message)
        {
            try
            {
                var requestBody = new NotificationRequest(user.Email.Address, message);

                var response = await _httpClient.PostAsJsonAsync("https://util.devi.tools/api/v1/notify", requestBody);

                if (!response.IsSuccessStatusCode)
                    return false;

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
