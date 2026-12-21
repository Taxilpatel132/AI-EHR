using System.Security.Cryptography;
using Authentication.Models;
using Isopoh.Cryptography.Argon2;
using Microsoft.AspNetCore.Identity;

namespace Authentication.Services;

public sealed class Argon2PasswordHasher : IPasswordHasher<User>
{
    private const int TimeCost = 3;
    private const int MemoryCost = 65536;
    private const int Parallelism = 1;
    private const int HashLength = 32;

    private static readonly Lazy<string> DummyPasswordHash = new(() => Hash(
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))));

    private readonly PasswordHasher<User> legacyHasher = new();

    public static string DummyHash => DummyPasswordHash.Value;

    public string HashPassword(User user, string password) => Hash(password);

    private static string Hash(string password) => Argon2.Hash(
        password,
        TimeCost,
        MemoryCost,
        Parallelism,
        Argon2Type.HybridAddressing,
        HashLength);

    public PasswordVerificationResult VerifyHashedPassword(User user, string hashedPassword, string providedPassword)
    {
        if (hashedPassword.StartsWith("$argon2", StringComparison.Ordinal))
        {
            try
            {
                return Argon2.Verify(hashedPassword, providedPassword)
                    ? PasswordVerificationResult.Success
                    : PasswordVerificationResult.Failed;
            }
            catch (Exception exception) when (exception is FormatException or ArgumentException or InvalidOperationException)
            {
                return PasswordVerificationResult.Failed;
            }
        }

        if (!IsLegacyIdentityHash(hashedPassword))
        {
            return PasswordVerificationResult.Failed;
        }

        // Successful legacy checks trigger AuthService to replace this hash with Argon2id.
        return legacyHasher.VerifyHashedPassword(user, hashedPassword, providedPassword) == PasswordVerificationResult.Failed
            ? PasswordVerificationResult.Failed
            : PasswordVerificationResult.SuccessRehashNeeded;
    }

    private static bool IsLegacyIdentityHash(string hash)
    {
        try
        {
            var decoded = Convert.FromBase64String(hash);
            return decoded.Length > 0 && decoded[0] is 0x00 or 0x01;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}