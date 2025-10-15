using System;
using System.Numerics;

class SimpleRSA
{
    static void Main()
    {
        Console.WriteLine("=== Упрощённая реализация RSA (числа до 31) ===");

        // 1. Выбираем два простых числа
        Console.Write("Введите простое число p (2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 1019, 2221): ");
        int p = int.Parse(Console.ReadLine());
        Console.Write("Введите простое число q (2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 661: ");
        int q = int.Parse(Console.ReadLine());
        if (p == q)
        {
            Console.WriteLine("Нельзя чтобы числа были равны");
            return;
        }
        int n = p * q;
        int phi = (p - 1) * (q - 1);

        Console.WriteLine($"\nВыбраны числа: p={p}, q={q}");
        Console.WriteLine($"Модуль n = p * q = {n}");
        Console.WriteLine($"Функция Эйлера φ(n) = (p-1)*(q-1) = {phi}");

        // 2. Выбираем e
        int e;
        while (true)
        {
            Console.Write($"Введите число e (1<e<{phi}), взаимнопростое с {phi}: ");
            e = int.Parse(Console.ReadLine());
            if (GCD(e, phi) == 1) break;
            Console.WriteLine("Число e не подходит, попробуйте другое.");
        }

        // 3. Находим d (обратное к e mod phi)
        int d = ModInverse(e, phi);

        Console.WriteLine($"\nОткрытый ключ: (e={e}, n={n})");
        Console.WriteLine($"Закрытый ключ: (d={d}, n={n})");

        // 4. Шифрование и расшифровка
        Console.Write("\nВведите сообщение (число < n): ");
        int m = int.Parse(Console.ReadLine());

        Console.WriteLine("\n=== Шифрование ===");
        BigInteger c = BigInteger.ModPow(m, e, n);
        Console.WriteLine($"c = (m^e) mod n = ({m}^{e}) mod {n} = {c}");

        Console.WriteLine("\n=== Расшифровка ===");
        BigInteger decrypted = BigInteger.ModPow(c, d, n);
        Console.WriteLine($"m = (c^d) mod n = ({c}^{d}) mod {n} = {decrypted}");

        Console.WriteLine($"\nИтог: исходное сообщение {m}, зашифрованное {c}, расшифрованное {decrypted}");
    }

    static int GCD(int a, int b)
    {
        while (b != 0)
        {
            int t = b;
            b = a % b;
            a = t;
        }
        return a;
    }

    //d такое, что d*e ≡ 1 mod phi
    static int ModInverse(int e, int phi)
    {
        for (int d = 1; d < phi; d++)
        {
            if ((d * e) % phi == 1)
                return d;
        }
        throw new Exception("Обратного элемента не существует!");
    }
}
