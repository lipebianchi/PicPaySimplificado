using PicPaySimplificado.Models;

namespace PicPaySimplificado.Infrastructure.Repository.Carteiras
{
    public interface IWalletRepository
    {
        Task CreateAsync(WalletEntity wallet);
        Task<WalletEntity?> GetByIdAsync(Guid id);
        Task UpdateAsync(WalletEntity wallet);
        Task CommitAsync();

        Task<List<WalletEntity>> GetAllAsync();

        Task<bool> ExistsByCpfAsync(string cpf);
        Task<bool> ExistsByEmailAsync(string email);
    }
}
