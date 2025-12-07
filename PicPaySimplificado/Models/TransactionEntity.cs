namespace PicPaySimplificado.Models
{
    public class TransactionEntity
    {
        public Guid Id { get; private set; }
        public Guid PayerId { get; private set; }
        public Guid PayeeId { get; private set; }
        public decimal Value { get; private set; }
        public DateTime CreationDate { get; private set; }

        protected TransactionEntity() { }

        public TransactionEntity(Guid payerId, Guid payeeId, decimal value)
        {
            Id = Guid.NewGuid();
            PayerId = payerId;
            PayeeId = payeeId;
            Value = value;
            CreationDate = DateTime.UtcNow;
        }
    }
}
