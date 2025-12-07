using System.Text.RegularExpressions;

namespace PicPaySimplificado.ValueObjects
{
    public record Cpf
    {
        public string Value { get; init; }

        public Cpf(string value)
        {
            this.Value = ValidateCpf(value);
        }

       public string ValidateCpf(string cpf)
        {

            if (string.IsNullOrEmpty(cpf)) 
                throw new ArgumentException("O CPF não pode ser vazio.");

            string cleanCpf = Regex.Replace(cpf, "[^0-9]", "");

            if (cleanCpf.Length != 11)
                throw new ArgumentException("O CPF deve conter 11 dígitos.");

            if (IsRepeatedDigits(cleanCpf))
                throw new ArgumentException("O CPF não pode conter valores repetidos. Ex: (111.111.111-11)");

            int sm, i, r, num, peso;
            char dig10, dig11;

            sm = 0;
            peso = 10;
            for(i = 0; i < 9; i++)
            {
                num = (int)(cleanCpf[i] - 48);
                sm = sm + (num * peso);
                peso = peso - 1;
            }

            r = 11 - (sm % 11);

            if ((r == 10) || (r == 11)) 
                dig10 = '0';
            else 
                dig10 = (char)(r + 48);

            sm = 0;
            peso = 11;

            for(i = 0; i < 10; i++)
            {
                num = (int)(cleanCpf[i] - 48);
                sm = sm + (num * peso);
                peso = peso - 1;
            }

            r = 11 - (sm % 11);

            if ((r == 10) || (r == 11))
                dig11 = '0';
            else
                dig11 = (char)(r + 48);

            if ((dig10 == cleanCpf[9]) && (dig11 == cleanCpf[10]))
                return cleanCpf;

            throw new ArgumentException("CPF Inválido (Dígitos verificadores não conferem)");
        }

        private bool IsRepeatedDigits(string s) => s == new string(s[0], s.Length);


        public override string ToString()
        {
            return Convert.ToUInt64(this.Value).ToString(@"000\.000\.000\-00");
        }
    }
}
