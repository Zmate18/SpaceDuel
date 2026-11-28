using System;

namespace SpaceDuel.Game
{
    public static class ConsoleInput
    {
        public static int ReadNumber(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write($"{prompt} ({min}-{max}): ");
                string line = Console.ReadLine();

                if (line == null)
                {
                    return min;
                }

                if (int.TryParse(line, out int number) && number >= min && number <= max)
                {
                    return number;
                }

                Console.WriteLine("Érvénytelen választás, próbáld újra!");
            }
        }

        public static string ReadText(string prompt, string defaultValue)
        {
            Console.Write($"{prompt} [{defaultValue}]: ");
            string line = Console.ReadLine();
            return string.IsNullOrWhiteSpace(line) ? defaultValue : line.Trim();
        }
    }
}
