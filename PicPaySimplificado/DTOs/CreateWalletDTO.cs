using PicPaySimplificado.Models.Enum;

namespace PicPaySimplificado.DTOs
{
    public record CreateWalletDTO(string FullName, string Cpf, string Email, string Password, UserType Type, decimal InitialBalance = 0);
}
