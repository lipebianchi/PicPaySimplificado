using PicPaySimplificado.Models;

namespace PicPaySimplificado.Service.Interface
{
    public interface INotificationService
    {
        Task<bool> SendNotificationAsync(WalletEntity user, string message);
    }
}
