using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace LoginMenuApp
{
    internal class Encriptador
    {
        private const int LongitudSal = 16;
        private const int LongitudHash = 20;
        private const int LongitudSalYHashCombinados = LongitudHash + LongitudSal;
        private const int Iteraciones = 7681;
        private const int InicioArray = 0;

        public static string GenerarHash(string contraseña)
        {
            byte[] sal = new byte[LongitudSal];
            new RNGCryptoServiceProvider().GetBytes(sal);

            Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(contraseña, sal, Iteraciones);
            byte[] hash = pbkdf2.GetBytes(LongitudHash);

            byte[] hashBytes = new byte[LongitudSalYHashCombinados];
            Array.Copy(sal, hashBytes, LongitudSal);
            Array.Copy(hash, InicioArray, hashBytes, LongitudSal, LongitudHash);

            return Convert.ToBase64String(hashBytes);
        }

        public static bool VerificarHash(string contraseñaPlana, string contraseñaHasheada)
        {
            byte[] hashBytes = Convert.FromBase64String(contraseñaHasheada);

            byte[] sal = new byte[LongitudSal];
            Array.Copy(hashBytes, sal, LongitudSal);

            Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(contraseñaPlana, sal, Iteraciones);
            byte[] hash = pbkdf2.GetBytes(20);
            
            byte[] hashAComparar = new byte[LongitudHash];
            Array.Copy(hashBytes, LongitudSal, hashAComparar, InicioArray, LongitudHash);

            return hash.SequenceEqual(hashAComparar);
        }
    }
}
