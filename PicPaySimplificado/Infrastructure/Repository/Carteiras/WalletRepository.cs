using Microsoft.EntityFrameworkCore;
using PicPaySimplificado.Models;

namespace PicPaySimplificado.Infrastructure.Repository.Carteiras
{
    public class WalletRepository : IWalletRepository
    {
        private readonly AppDbContext _context;

        public WalletRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<WalletEntity>> GetAllAsync()
        {
            return await _context.Wallets.AsNoTracking().ToListAsync();
        }

        public async Task CreateAsync(WalletEntity wallet)
        {
            await _context.Wallets.AddAsync(wallet);
        }

        public async Task<WalletEntity?> GetByIdAsync(Guid id)
        {
            return await _context.Wallets.FirstOrDefaultAsync(w => w.Id == id);
        }

        public async Task UpdateAsync(WalletEntity wallet)
        {
            _context.Wallets.Update(wallet);
        }

        public async Task<bool> ExistsByCpfAsync(string cpf)
        {
            return await _context.Wallets.AnyAsync(w => w.Cpf.Value == cpf);
        }

        public async Task<bool> ExistsByEmailAsync(string email)
        {
            return await _context.Wallets.AnyAsync(w => w.Email.Address == email);
        }

        public async Task CommitAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
