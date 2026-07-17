using System;
using System.Collections.Generic;
using System.Text;
using System.IO;


namespace ThreadLogger
{
    public class Statistics
    {
        private Dictionary<string, int> lines = new Dictionary<string, int>();

        private int errors = 0;
        public void AddLine(string file)
        {
            if (lines.ContainsKey(file))
            {
                lines[file]++;
            }
            else
            {
                lines[file] = 1;
            }
        }

        public void AddError()
        {
            errors++;
        }

        public void Show(string folder)
        {
            Console.WriteLine("Кількість записаних рядків:");

            foreach (var item in lines)
            {
                Console.WriteLine(item.Key + " : " + item.Value);
            }

            Console.WriteLine("Кількість помилок та попереджень: " + errors);

            string archive = Path.Combine(folder, "logs_archive.zip");

            if (File.Exists(archive))
            {
                FileInfo info = new FileInfo(archive);

                Console.WriteLine("Розмір архіву: " + info.Length + " байт");
            }
            else
            {
                Console.WriteLine("Архів не створено");
            }
        }
    }
}
