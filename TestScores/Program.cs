using System.Text;

namespace TestScores;

// Практична робота №1, варіант 1: статистика результатів тестування
internal class Program
{
    private const string NoData = "Немає даних.";

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8; // щоб українські літери виводилися правильно

        int[] scores = Array.Empty<int>(); // бали студентів, спочатку порожньо
        bool isRunning = true;

        while (isRunning)
        {
            PrintMenu();
            int choice = ReadInt("Ваш вибір: ", 0, 5);
            Console.WriteLine();

            isRunning = choice switch
            {
                0 => false,
                1 => HandleAdd(ref scores),
                2 => HandleShowAll(scores),
                3 => HandleAverage(scores),
                4 => HandleMinMax(scores),
                5 => HandleDistribution(scores),
                _ => true
            };
        }

        Console.WriteLine("До побачення!");
    }

    private static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("=== Статистика результатів тестування ===");
        Console.WriteLine("1. Додати результат");
        Console.WriteLine("2. Показати всі результати");
        Console.WriteLine("3. Показати середній бал");
        Console.WriteLine("4. Показати найвищий і найнижчий бал");
        Console.WriteLine("5. Показати розподіл за категоріями");
        Console.WriteLine("0. Вихід");
    }

    // Запитує ціле число, доки не введуть коректне значення з діапазону
    private static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            // ввід закрито (Ctrl+Z): повертаємо мінімум, щоб не зациклитися
            if (input is null)
                return min;

            if (int.TryParse(input, out int value) && value >= min && value <= max)
                return value;

            Console.WriteLine($"Помилка: введіть ціле число від {min} до {max}.");
        }
    }

    // ---------- Обробники пунктів меню ----------

    private static bool HandleAdd(ref int[] scores)
    {
        int score = ReadInt("Введіть бал (0-100): ", 0, 100);
        AddScore(ref scores, score);
        Console.WriteLine($"Бал {score} додано. Усього результатів: {scores.Length}.");
        return true;
    }

    private static bool HandleShowAll(int[] scores)
    {
        if (scores.Length == 0)
        {
            Console.WriteLine(NoData);
            return true;
        }

        Console.WriteLine("Усі результати:");
        for (int i = 0; i < scores.Length; i++)
            Console.WriteLine($"  {i + 1}. {scores[i]}");

        return true;
    }

    private static bool HandleAverage(int[] scores)
    {
        if (scores.Length == 0)
            Console.WriteLine(NoData);
        else
            Console.WriteLine($"Середній бал: {CalculateAverage(scores):F2}");

        return true;
    }

    private static bool HandleMinMax(int[] scores)
    {
        if (scores.Length == 0)
        {
            Console.WriteLine(NoData);
            return true;
        }

        int max = FindMaxIndex(scores);
        int min = FindMinIndex(scores);
        Console.WriteLine($"Найвищий бал: {scores[max]} (позиція {max + 1})");
        Console.WriteLine($"Найнижчий бал: {scores[min]} (позиція {min + 1})");
        return true;
    }

    private static bool HandleDistribution(int[] scores)
    {
        if (scores.Length == 0)
        {
            Console.WriteLine(NoData);
            return true;
        }

        string[] categories = { "відмінно", "добре", "задовільно", "незадовільно" };

        Console.WriteLine("Розподіл за категоріями:");
        foreach (string category in categories)
            Console.WriteLine($"  {category}: {CountCategory(scores, category)}");

        return true;
    }

    // ---------- Робота з даними ----------

    private static void AddScore(ref int[] scores, int score)
    {
        Array.Resize(ref scores, scores.Length + 1); // збільшуємо масив на 1
        scores[^1] = score;                          // ^1 - останній елемент
    }

    private static double CalculateAverage(int[] scores)
    {
        if (scores.Length == 0)
            return 0;

        int sum = 0;
        foreach (int score in scores)
            sum += score;

        return (double)sum / scores.Length;
    }

    // Повертає індекс першого найбільшого елемента
    private static int FindMaxIndex(int[] scores)
    {
        int index = 0;
        for (int i = 1; i < scores.Length; i++)
            if (scores[i] > scores[index])
                index = i;
        return index;
    }

    // Повертає індекс першого найменшого елемента
    private static int FindMinIndex(int[] scores)
    {
        int index = 0;
        for (int i = 1; i < scores.Length; i++)
            if (scores[i] < scores[index])
                index = i;
        return index;
    }

    private static string GetCategory(int score) => score switch
    {
        >= 90 => "відмінно",
        >= 75 => "добре",
        >= 60 => "задовільно",
        _ => "незадовільно"
    };

    private static int CountCategory(int[] scores, string category)
    {
        int count = 0;
        foreach (int score in scores)
            if (GetCategory(score) == category)
                count++;
        return count;
    }
}
