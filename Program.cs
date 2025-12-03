using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;

namespace lab7v7
{
    class Program
    {
        static void Main()
        {
            try
            {
                var fileProcessor = new FileProcessor();
                var networkClient = new NetworkClient();

                Func<Exception, bool> shouldRetry = (ex) =>
                    ex is IOException || ex is HttpRequestException;

                Console.WriteLine("=== Читання з файлу ===");

                var usersFromFile = RetryHelper.ExecuteWithRetry(
                    () => fileProcessor.LoadUsernames("users.txt"),
                    retryCount: 5,
                    initialDelay: TimeSpan.FromMilliseconds(300),
                    shouldRetry: shouldRetry
                );

                Console.WriteLine("✔ Файл прочитано:");
                foreach (var u in usersFromFile)
                    Console.WriteLine($" - {u}");

                Console.WriteLine("\n=== Запит до API ===");

                var usersFromApi = RetryHelper.ExecuteWithRetry(
                    () => networkClient.GetUsersFromApi("https://example.com/api/users"),
                    retryCount: 4,
                    initialDelay: TimeSpan.FromMilliseconds(400),
                    shouldRetry: shouldRetry
                );

                Console.WriteLine("✔ Дані API отримано:");
                foreach (var u in usersFromApi)
                    Console.WriteLine($" - {u}");

                Console.WriteLine("\n=== ПІДСУМОК ===");
                Console.WriteLine($"Користувачів з файлу: {usersFromFile.Count}");
                Console.WriteLine($"Користувачів з API:   {usersFromApi.Count}");
                Console.WriteLine($"Разом:                {usersFromFile.Count + usersFromApi.Count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine();
                Console.WriteLine("⚠ Сталася помилка:");
                Console.WriteLine(ex.GetType().Name);
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine();
            Console.WriteLine("Натисніть будь-яку клавішу, щоб вийти...");
            Console.ReadKey();
        }
    }
}
