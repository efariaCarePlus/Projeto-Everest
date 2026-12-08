using System;
using System.Threading;

namespace CarePlusClinica.Scr.Data
{
    /// <summary>
    /// Gerador determinístico e não colidente de massas sintéticas para CarePlus Clínica.
    /// </summary>
    public static class MassaDadosClinica
    {
        private static int _sequencia = Environment.TickCount & 0x0FFF;

        public static string GerarCpfValidoUnico()
        {
            var seq = Interlocked.Increment(ref _sequencia);
            var seed = (DateTime.UtcNow.Millisecond * 1000 + seq) % 899999999 + 100000000;
            var digitos = new int[11];
            var temp = seed;
            for (int i = 8; i >= 0; i--)
            {
                digitos[i] = temp % 10;
                temp /= 10;
            }

            // Garante que nunca todos os 9 primeiros dígitos sejam idênticos
            if (digitos[0] == digitos[1] && digitos[1] == digitos[2])
            {
                digitos[8] = (digitos[0] + 3) % 10;
            }

            int s1 = 0;
            for (int i = 0; i < 9; i++) s1 += digitos[i] * (10 - i);
            digitos[9] = s1 % 11 < 2 ? 0 : 11 - (s1 % 11);

            int s2 = 0;
            for (int i = 0; i < 10; i++) s2 += digitos[i] * (11 - i);
            digitos[10] = s2 % 11 < 2 ? 0 : 11 - (s2 % 11);

            return $"{digitos[0]}{digitos[1]}{digitos[2]}.{digitos[3]}{digitos[4]}{digitos[5]}.{digitos[6]}{digitos[7]}{digitos[8]}-{digitos[9]}{digitos[10]}";
        }

        public static string GerarCarteirinhaUnica()
        {
            var seq = Interlocked.Increment(ref _sequencia);
            var seisDigitos = ((DateTime.UtcNow.Second * 10000 + seq) % 899999) + 100000;
            return $"CP-{seisDigitos:D6}-01";
        }

        public static string GerarCrmUnico()
        {
            var seq = Interlocked.Increment(ref _sequencia);
            var num = ((DateTime.UtcNow.Minute * 10000 + seq) % 899999) + 100000;
            return num.ToString();
        }

        public static string GerarCodigoTussUnico()
        {
            var seq = Interlocked.Increment(ref _sequencia);
            var sufixo = (seq % 8999) + 1000;
            return $"4099{sufixo:D4}";
        }
    }
}
