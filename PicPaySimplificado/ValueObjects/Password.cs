using System.Text.RegularExpressions;

namespace PicPaySimplificado.ValueObjects
{
    public record Password
    {
        public string Value { get; init; }

        public Password(string password)
        {
            Value = ValidatePassword(password);
        }


        public string ValidatePassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("A senha não pode ser vazia.");

            if (password.Length < 8)
                throw new ArgumentException("A senha deve conter pelo menos 8 caracteres.");

            string pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$";

            if (!Regex.IsMatch(password, pattern))
                throw new ArgumentException("A senha deve conter pelo menos: 1 letra maiúscula, 1 letra minúscula, 1 número e 1 caractere especial.");

            return password;
        }


        public override string ToString() => Value;
      
    }
}
