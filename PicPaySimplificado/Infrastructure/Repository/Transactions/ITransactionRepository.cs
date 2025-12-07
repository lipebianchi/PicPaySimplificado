using PicPaySimplificado.Models;

namespace PicPaySimplificado.Infrastructure.Repository.Transactions
{
    public interface ITransactionRepository
    {
        Task CreateAsync(TransactionEntity transaction);
    }
}
