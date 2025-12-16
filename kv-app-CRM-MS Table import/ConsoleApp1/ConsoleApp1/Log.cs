using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public static class Log
    {
        public static string report = "";
        public static string date = DateTime.Now.ToString("yyyy-MM-dd");

        // Log Data to Desktop Folder
        public static void log(string log)
        {
            string path = Properties.Settings.Default.LogFolder;

            bool exists = Directory.Exists(path);
            if (!exists) { Directory.CreateDirectory(path); }

            // Append Date time:
            log = $"{DateTime.Now.ToString("[hh:mm(ss)]:")} {log}\n";
            report += log;
            Console.WriteLine(log);

            string filePath = $@"{path}\{date} log.txt";


            // If file does not exist, write all text
            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, log);
            }
            else { File.AppendAllText(filePath, log); }
        }
    }
}
