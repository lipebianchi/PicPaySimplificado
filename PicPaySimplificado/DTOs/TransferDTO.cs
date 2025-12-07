namespace PicPaySimplificado.DTOs
{
    public record TransferDTO(
        Guid PayerId,
        Guid PayeeId,
        decimal Value
    );
    
}
