using Microsoft.AspNetCore.Identity;
using Pulse.Application.Interfaces;

namespace Pulse.Application.Security;

public class PasswordHasher : IPasswordHasher
{
    private readonly Microsoft.AspNetCore.Identity.PasswordHasher<object> _passwordHasher = new();

    public string Hash(string password)
    {
        return _passwordHasher.HashPassword(new object(), password);
    }

    public bool Verify(string hashedPassword, string password)
    {
        return _passwordHasher.VerifyHashedPassword(new object(), hashedPassword, password)
               == PasswordVerificationResult.Success;
    }
}