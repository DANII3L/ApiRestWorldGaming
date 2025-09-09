using ApiRestWorldGaming.Models;

namespace ApiRestWorldGaming.Interface
{
    public interface IPasswordArgon2
    {
        string Argon2(string password);
        bool VerifyArgon2(string password, string hash);
    }
}
