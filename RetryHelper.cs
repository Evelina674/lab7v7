using System;
using System.Threading;

namespace lab7v7
{
    public static class RetryHelper
    {
        public static T ExecuteWithRetry<T>(
            Func<T> operation,
            int retryCount = 3,
            TimeSpan initialDelay = default,
            Func<Exception, bool> shouldRetry = null)
        {
            if (initialDelay == default)
                initialDelay = TimeSpan.FromMilliseconds(500);

            for (int attempt = 1; attempt <= retryCount; attempt++)
            {
                try
                {
                    return operation();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Спроба {attempt} не вдалася: {ex.GetType().Name} — {ex.Message}");

                    if (attempt == retryCount || (shouldRetry != null && !shouldRetry(ex)))
                    {
                        Console.WriteLine("Більше повторних спроб не буде.");
                        throw;
                    }

                    var delay = TimeSpan.FromMilliseconds(initialDelay.TotalMilliseconds * Math.Pow(2, attempt - 1));
                    Console.WriteLine($"Очікування {delay.TotalMilliseconds} мс перед повторною спробою...");
                    Thread.Sleep(delay);
                }
            }

            throw new Exception("Операцію виконати неможливо.");
        }
    }
}
