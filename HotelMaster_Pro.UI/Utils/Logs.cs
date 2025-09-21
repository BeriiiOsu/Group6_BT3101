using System;
using System.Configuration;
using System.IO;

namespace HotelMaster_Pro.UI.Utils
{
    public static class Logs
    {
        private static readonly string LogPath;
        private static readonly object LockObject = new object();

        static Logs()
        {
            string fileName = ConfigurationManager.AppSettings["LogFileName"]?.ToString() ?? "Logs\\HotelMasterProSystem.log";
            string directory = Path.GetDirectoryName(fileName);

            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            LogPath = fileName;
        }

        public static void LogInformation(string message)
        {
            WriteLog("- INFO", message);
        }

        public static void LogWarning(string message)
        {
            WriteLog("- WARN", message);
        }

        public static void LogError(string message)
        {
            WriteLog("- ERROR", message);
        }

        public static void LogUserActivity(string username, string activity)
        {
            WriteLog("USER_ACTIVITY", $"User: {username} - {activity}");
        }
        private static void WriteLog(string level, string message)
        {
            lock (LockObject)
            {
                try
                {
                    string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";
                    File.AppendAllText(LogPath, logEntry + Environment.NewLine);
                }
                catch (Exception ex) { Console.WriteLine($"Logging failed: {ex.Message}"); }
            }
        }

        public static void ClearOldLogs(int daysToKeep = 30)
        {
            try
            {
                if (File.Exists(LogPath))
                {
                    FileInfo fileInfo = new FileInfo(LogPath);
                    if (fileInfo.CreationTime < DateTime.Now.AddDays(-daysToKeep))
                    {
                        string archivePath = Path.Combine(
                            Path.GetDirectoryName(LogPath),
                            $"Archive_{DateTime.Now:yyyyMMdd}_{Path.GetFileName(LogPath)}"
                        );
                        File.Move(LogPath, archivePath);
                        LogInformation("Log file archived and new log started");
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine($"Failed to clear old logs: {ex.Message}"); }
        }
    }
}
