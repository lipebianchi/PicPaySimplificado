using PicPaySimplificado.DTOs;
using PicPaySimplificado.Infrastructure.Repository.Carteiras;
using PicPaySimplificado.Infrastructure.Repository.Transactions;
using PicPaySimplificado.Models;
using PicPaySimplificado.Service.Interface;

namespace PicPaySimplificado.Service.UseCase
{
    public class TransferUseCase
    {
        private readonly IWalletRepository _walletRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly ITransferService _transferService;
        private readonly INotificationService _notificationService;

        public TransferUseCase(IWalletRepository walletRepository, ITransactionRepository transactionRepository, ITransferService transferService, INotificationService notificationService)
        {
            _walletRepository = walletRepository;
            _transactionRepository = transactionRepository;
            _transferService = transferService;
            _notificationService = notificationService;
        }

        public async Task<TransactionEntity> ExecuteAsync(TransferDTO transferDto)
        {
            var payer = await _walletRepository.GetByIdAsync(transferDto.PayerId);
            var payee = await _walletRepository.GetByIdAsync(transferDto.PayeeId);

            if (payer == null || payee == null)
                throw new ArgumentException("Pagador ou beneficiário não encontrado.");

            await _transferService.PerformTransfer(payer, payee, transferDto.Value);

            await _walletRepository.UpdateAsync(payer);
            await _walletRepository.UpdateAsync(payee);

            var transaction = new TransactionEntity(payer.Id, payee.Id, transferDto.Value);

            await _transactionRepository.CreateAsync(transaction);

            await _walletRepository.CommitAsync();

            try
            {
                await _notificationService.SendNotificationAsync(payee, "Você recebeu uma transferência!");
                
            }
            catch
            {
                Console.WriteLine("Transferência realizada com sucesso! Notificação falhou!");
            }

            return transaction;
        }
    }
}
