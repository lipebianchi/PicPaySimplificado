using PicPaySimplificado.Models;
using PicPaySimplificado.Models.Enum;
using PicPaySimplificado.Service.Interface;

namespace PicPaySimplificado.Service
{
    public class TransferService : ITransferService
    {

        private readonly IAuthorizeService _authorizeService;

        public TransferService(IAuthorizeService authorizeService) { _authorizeService = authorizeService; }

        public async Task PerformTransfer(WalletEntity payer, WalletEntity payee, decimal value)
        {
            if (payer.Type == UserType.ShopKeeper)
                throw new InvalidOperationException("Lojistas não podem efetuar transferência.");

            var isAuthorized = await _authorizeService.AuthorizeAsync();

            if (!isAuthorized)
                throw new UnauthorizedAccessException("Transferência não autorizada pelo serviço externo");

            payer.Debit(value);
            payee.Deposit(value);
        }
    }
}
