
using System;
using System.IO;

namespace IoTDeviceMonitor.Utilities
{
    public class FileLogger
    {
        private static readonly FileLogger instance = new FileLogger();

        private readonly string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "device_log.txt");

        private FileLogger()
        {
        }

        public static FileLogger Instance
        {
            get { return instance; }
        }

        public void Log(string message)
        {
            string logMessage = $"{DateTime.Now}: {message}";
            File.AppendAllText(filePath, logMessage + Environment.NewLine);
        }
    }
}
