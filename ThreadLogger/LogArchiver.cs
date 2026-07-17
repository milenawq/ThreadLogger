using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.IO.Compression;
using System.Threading;

namespace ThreadLogger
{
    public class LogArchiver
    {
        private string folder;

        public LogArchiver(string folder)
        {
            this.folder = folder;
        }

        public void Start(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                Thread.Sleep(5000);

                string[] files = Directory.GetFiles(folder, "Thread*.txt");

                foreach (string file in files)
                {
                    FileInfo info = new FileInfo(file);

                    if (info.Length > 1024)
                    {
                        string zip = Path.Combine(folder, "logs_archive.zip");

                        using (ZipArchive archive = ZipFile.Open( zip, ZipArchiveMode.Update))
                        {
                            var oldEntry = archive.GetEntry(Path.GetFileName(file));

                            if (oldEntry != null)
                            {
                                oldEntry.Delete();
                            }

                            archive.CreateEntryFromFile(file, Path.GetFileName(file));
                        }

                        File.WriteAllText(file, "");

                    }
                }
            }
        }
    }
}
