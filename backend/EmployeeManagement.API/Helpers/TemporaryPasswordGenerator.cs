
using System.Security.Cryptography;

namespace EmployeeManagement.API.Helpers;

public static class TemporaryPasswordGenerator
{
    private const string Uppercase = "ABCDEFGHJKLMNPQRSTUVWXYZ";
    private const string Lowercase = "abcdefghijkmnopqrstuvwxyz";
    private const string Digits = "23456789";
    private const string Special = "!@#$%&*";

    private const string AllCharacters =
        Uppercase + Lowercase + Digits + Special;

    public static string Generate(int length = 12)
    {
        if (length < 8)
        {
            throw new ArgumentException(
                "Password length must be at least 8.");
        }

        var password = new List<char>
        {
            GetRandomCharacter(Uppercase),
            GetRandomCharacter(Lowercase),
            GetRandomCharacter(Digits),
            GetRandomCharacter(Special)
        };

        while (password.Count < length)
        {
            password.Add(GetRandomCharacter(AllCharacters));
        }

        return new string(password
            .OrderBy(_ => RandomNumberGenerator.GetInt32(int.MaxValue))
            .ToArray());
    }

    private static char GetRandomCharacter(string characters)
    {
        return characters[
            RandomNumberGenerator.GetInt32(characters.Length)];
    }
}
