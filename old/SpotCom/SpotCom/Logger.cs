using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Threading;

namespace Skreeky
{
    public class Logger
    {
        public enum Severity
        {
            Debug,
            Information,
            Warning,
            Error,
            Fatal
        }

        private static Mutex mutex = new Mutex();

        public static string LogFilePath = @"c:\temp\LogFile.txt";

        public static Severity LogLevel = Severity.Information;

        public static void Log(int logID, string message, Severity severity)
        {
            if ((int)severity >= (int)LogLevel)
            {
                mutex.WaitOne();
                try
                {
                    StreamWriter sw = new StreamWriter(LogFilePath, true);
                    sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.ff") + "\t" + logID.ToString() + "\t" + severity.ToString() + "\t" + message);
                    sw.Flush();
                    sw.Close();
                }
                finally
                {
                    mutex.ReleaseMutex();
                }
            }
        }
    }
}
