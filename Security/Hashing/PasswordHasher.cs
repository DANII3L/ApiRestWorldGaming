using System.Security.Cryptography;
using System.Text;
using ApiRestWorldGaming.Interface;
using Konscious.Security.Cryptography;

namespace ApiRestWorldGaming.Security.Hashing
{

    public class PasswordHasher : IPasswordArgon2
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;

        /// <summary>
        /// Crea un hash de la contraseña usando Argon2
        /// </summary>
        /// <param name="password">La contraseña a hashear</param>
        /// <returns>El hash de la contraseña</returns>
        public string Argon2(string password)
        {
            var salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(salt);

            var hash = CreateArgon2Hash(password, salt);

            var combinedBytes = new byte[SaltSize + HashSize];
            Buffer.BlockCopy(salt, 0, combinedBytes, 0, SaltSize);
            Buffer.BlockCopy(hash, 0, combinedBytes, SaltSize, HashSize);

            return Convert.ToBase64String(combinedBytes);
        }

        /// <summary>
        /// Verifica si la contraseña es correcta usando Argon2
        /// </summary>
        /// <param name="password">La contraseña a verificar</param>
        /// <param name="storedHash">El hash de la contraseña almacenada</param>
        /// <returns>True si la contraseña es correcta, false en caso contrario</returns>
        public bool VerifyArgon2(string password, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(storedHash))
                return false;

            try
            {
                var combinedBytes = Convert.FromBase64String(storedHash);
                if (combinedBytes.Length != SaltSize + HashSize)
                    return false;

                var salt = new byte[SaltSize];
                Buffer.BlockCopy(combinedBytes, 0, salt, 0, SaltSize);

                var storedHashBytes = new byte[HashSize];
                Buffer.BlockCopy(combinedBytes, SaltSize, storedHashBytes, 0, HashSize);

                var newHash = CreateArgon2Hash(password, salt);

                return CryptographicOperations.FixedTimeEquals(storedHashBytes, newHash);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        /// <summary>
        /// Crea un hash de la contraseña usando Argon2
        /// </summary>
        /// <param name="password">La contraseña a hashear</param>
        /// <param name="salt">El sal para el hash</param>
        /// <returns>El hash de la contraseña</returns>
        private byte[] CreateArgon2Hash(string password, byte[] salt)
        {
            var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
            {
                Salt = salt,
                DegreeOfParallelism = 4,
                Iterations = 4,
                MemorySize = 65536
            };

            return argon2.GetBytes(HashSize);
        }
    }
}
