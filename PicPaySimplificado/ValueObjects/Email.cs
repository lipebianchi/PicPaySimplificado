using System.Text.RegularExpressions;

namespace PicPaySimplificado.ValueObjects
{
    public record Email
    {
        public string Address { get; init; }
        public Email(string address)
        {
            this.Address = ValidateEmail(address);
        }

        public string ValidateEmail(string address)
        {
            if(string.IsNullOrEmpty(address))
                throw new ArgumentNullException("O E-mail não pode ser vazio.");

            string pattern = @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$";

            if (!Regex.IsMatch(address, pattern))
                throw new ArgumentException("Formato de e-mail inválido.");


            return address;
        }

        public override string ToString() => Address;
    }
}
