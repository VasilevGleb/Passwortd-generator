using System;
using System.Security.Cryptography;
using System.Text;

class Program
{
    private const string Letters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string Digits = "0123456789";
    private const string Specials = "!@#$%^&*()-_=+[]{};:,.<>?/\\|";

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Генератор паролей (консольное приложение)");
        int length = ReadInt("Введите длину пароля (1-25): ", 1, 25);
        bool useLetters = ReadBool("Включать буквы? (д/н): ");
        bool useDigits = ReadBool("Включать цифры? (д/н): ");
        bool useSpecials = ReadBool("Включать спецсимволы? (д/н): ");

        if (!useLetters && !useDigits && !useSpecials)
        {
            Console.WriteLine("Нужно выбрать хотя бы одну категорию символов. Выход.");
            return;
        }

        string password = GeneratePassword(length, useLetters, useDigits, useSpecials);
        Console.WriteLine();
        Console.WriteLine("Сгенерированный пароль:");
        Console.WriteLine(password);
        Console.WriteLine();
        Console.WriteLine("Нажмите Enter что бы выйти");
        Console.ReadLine();
    }

    static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (int.TryParse(input, out int value))
            {
                if (value >= min && value <= max) return value;
            }
            Console.WriteLine($"Введите целое число от {min} до {max}.");
        }
    }

    static bool ReadBool(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input)) continue;
            char c = char.ToLowerInvariant(input.Trim()[0]);
            if (c == 'д' || c == 'y') return true;
            if (c == 'н' || c == 'n') return false;
            Console.WriteLine("Введите 'д' (да) или 'н' (нет). Можно использовать y/n.");
        }
    }

    static string GeneratePassword(int length, bool letters, bool digits, bool specials)
    {
        var pools = new StringBuilder();
        if (letters) pools.Append(Letters);
        if (digits) pools.Append(Digits);
        if (specials) pools.Append(Specials);

        string all = pools.ToString();
        var sb = new StringBuilder(length);

        for (int i = 0; i < length; i++)
        {
            sb.Append(GetRandomChar(all));
        }

        return sb.ToString();
    }

    static char GetRandomChar(string pool)
    {
        int idx = RandomNumberGenerator.GetInt32(pool.Length);
        return pool[idx];
    }
}