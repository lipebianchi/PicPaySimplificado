using PicPaySimplificado.Models;

namespace PicPaySimplificado.Infrastructure.Repository.Transactions
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly AppDbContext _context;

        public TransactionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(TransactionEntity transaction)
        {
            await _context.Set<TransactionEntity>().AddAsync(transaction);
        }
    }
}
