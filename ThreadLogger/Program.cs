using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace ThreadLogger
{
    public class Program
    {
        static async Task Main(string[] args)
        {
            string logFolder = Path.Combine(Directory.GetCurrentDirectory(), "Logs");

            Directory.CreateDirectory(logFolder);

            Statistics statistics = new Statistics();
            LogWriter writer = new LogWriter(statistics);
            LogArchiver archiver = new LogArchiver(logFolder);
            LogAnalyzer analyzer = new LogAnalyzer(logFolder, statistics);

            CancellationTokenSource tokenSource = new CancellationTokenSource();

            List<Task> threads = new List<Task>();

            for (int i = 1; i <= 5; i++)
            {
                int id = i;

                threads.Add(Task.Run(async () =>
                {
                    string file = Path.Combine(logFolder, $"Thread_{id}.txt");

                    Random random = new Random();

                    for (int j = 0; j < 30; j++)
                    {
                        await Task.Delay(random.Next(200, 500));

                        int number = random.Next(1, 100);

                        string message;

                        if (number < 10)
                        {
                            message = $"Thread {id}: Помилка під час обробки даних";
                        }
                        else if (number < 20)
                        {
                            message = $"Thread {id}: Warning";
                        }
                        else
                        {
                            message = $"Thread {id}: Дані успішно оброблено";
                        }

                        await writer.WriteAsync(file, message);

                        Console.WriteLine($"Потік {id}: {message}");
                    }
                }));
            }

            Task archiveTask = Task.Run(() =>
            {
                archiver.Start(tokenSource.Token);
            });

            Task analyzeTask = Task.Run(() =>
            {
                analyzer.Start(tokenSource.Token);
            });

            await Task.WhenAll(threads);

            tokenSource.Cancel();

            await archiveTask;
            await analyzeTask;

            Console.WriteLine("\n===== Статистика =====");

            statistics.Show(logFolder);

            Console.WriteLine("\nПрограма успішно завершена");

            Console.ReadLine();
        }
    }
}