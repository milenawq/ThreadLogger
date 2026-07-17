using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using ThreadLogger;


namespace ThreadLogger
{
    public class LogWriter
    {
        private Statistics statistics;

        public LogWriter(Statistics statistics)
        {
            this.statistics = statistics;
        }

        public async Task WriteAsync(string file, string text)
        {
            using (StreamWriter writer = new StreamWriter(file, true))
            {
                await writer.WriteLineAsync(text);
            }

            statistics.AddLine(Path.GetFileName(file));
        }
    }
}
