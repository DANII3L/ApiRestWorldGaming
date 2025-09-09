using Konscious.Security.Cryptography;
using System.Security.Cryptography;
using System.Text;
using ApiRestWorldGaming.Interface;

namespace ApiRestWorldGaming.Security.Hashing
{

    public class PasswordHasher : IPasswordArgon2
    {
        private const int SaltSize = 16; // 128 bits
        private const int HashSize = 32; // 256 bits
        private const int DegreeOfParallelism = 4; // Ajustable según los núcleos de CPU
        private const int Iterations = 4; // Número de pasadas
        private const int MemorySize = 65536; // 64 MB, ajustable según la RAM disponible

        public string Argon2(string password)
        {
            var salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            var hash = CreateArgon2Hash(password, salt);

            var combinedBytes = new byte[SaltSize + HashSize];
            Buffer.BlockCopy(salt, 0, combinedBytes, 0, SaltSize);
            Buffer.BlockCopy(hash, 0, combinedBytes, SaltSize, HashSize);

            return Convert.ToBase64String(combinedBytes);
        }

        public bool VerifyArgon2(string password, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(storedHash))
            {
                return false;
            }

            try
            {
                var combinedBytes = Convert.FromBase64String(storedHash);
                if (combinedBytes.Length != SaltSize + HashSize)
                {
                    return false;
                }

                var salt = new byte[SaltSize];
                Buffer.BlockCopy(combinedBytes, 0, salt, 0, SaltSize);

                var storedHashBytes = new byte[HashSize];
                Buffer.BlockCopy(combinedBytes, SaltSize, storedHashBytes, 0, HashSize);

                var newHash = CreateArgon2Hash(password, salt);

                return CryptographicOperations.FixedTimeEquals(storedHashBytes, newHash);
            }
            catch (FormatException)
            {
                // El hash almacenado no es un Base64 válido
                return false;
            }
        }

        private byte[] CreateArgon2Hash(string password, byte[] salt)
        {
            var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
            {
                Salt = salt,
                DegreeOfParallelism = DegreeOfParallelism,
                Iterations = Iterations,
                MemorySize = MemorySize
            };

            return argon2.GetBytes(HashSize);
        }
    }
} 
