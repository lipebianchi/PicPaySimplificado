namespace PicPaySimplificado.DTOs
{
    public record WalletResponseDTO(Guid id, string FullName, string Cpf, string Email, decimal Balance, string Type);
}
