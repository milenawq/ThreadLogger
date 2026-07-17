using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace ThreadLogger
{
    public class LogAnalyzer
    {
        private string folder;

        private Statistics statistics;

        public LogAnalyzer(string folder, Statistics statistics)
        {
            this.folder = folder;
            this.statistics = statistics;
        }

        public void Start(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                Thread.Sleep(10000);

                Regex regex = new Regex("Помилка|Warning|Exception");

                string result = Path.Combine(folder, "ErrorLogs.txt");



                string[] files = Directory.GetFiles(folder, "Thread*.txt");

                foreach (string file in files)
                {
                    string[] lines = File.ReadAllLines(file);

                    foreach (string line in lines)
                    {
                        if (regex.IsMatch(line))
                        {
                            File.AppendAllText(result, line + "\n");

                            statistics.AddError();
                        }
                    }
                }
            }
        }
    }
}
