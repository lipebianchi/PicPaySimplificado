using PicPaySimplificado.Models;

namespace PicPaySimplificado.Service.Interface
{
    public interface ITransferService
    {

        Task PerformTransfer(WalletEntity payer, WalletEntity payee, decimal value);
    }
}
