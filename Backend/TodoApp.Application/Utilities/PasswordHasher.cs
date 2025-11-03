using System.Security.Cryptography;
using System.Text;
using TodoApp.Application.Contracts;

namespace TodoApp.Application.Utilities;

public class PasswordHasher : IPasswordHasher
{
    public string Hash(string password)
    {
        using var sha256 = SHA256.Create();
        var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(hashBytes);
    }
}