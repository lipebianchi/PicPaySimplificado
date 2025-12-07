using PicPaySimplificado.Models.Enum;
using PicPaySimplificado.ValueObjects;

namespace PicPaySimplificado.Models
{
    public class WalletEntity
    {
        public Guid Id { get; private set; }

        public string FullName { get; private set; }
        public Cpf Cpf { get; private set; }
        public Email Email { get; private set; }
        public string PasswordHash { get; private set; }
        public decimal Balance { get; private set; }
        public UserType Type { get; private set; }


        public WalletEntity(string FullName, string Cpf, string Email, string Password, UserType Type)
        {
            Id = Guid.NewGuid();

            Balance = 0;

            this.FullName = FullName;
            this.Cpf = new Cpf(Cpf);
            this.Email = new Email(Email);
            this.Type = Type;

            SetPassword(new Password(Password));
        }

        protected WalletEntity() { }

        private void SetPassword(Password password)
        {
            this.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password.Value);
        }

        public bool ValidatePasswordLogin(string rawPasswordInput)
        {
            return BCrypt.Net.BCrypt.Verify(rawPasswordInput, this.PasswordHash);
        }


        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("O valor do depósito deve ser maior que zero.");

            Balance += amount;
        }

        public void Debit(decimal amount)
        {
            if (this.Balance - amount < 0)
                throw new ArgumentException("Saldo insuficiente.");

            this.Balance -= amount;
        }
    }
}
