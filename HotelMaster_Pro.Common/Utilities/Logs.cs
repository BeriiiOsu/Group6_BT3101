using System;
using System.Configuration;
using System.IO;
using System.Threading;
using System.Threading.Tasks;


namespace HotelMaster_Pro.Common.Utilities
{
    public static class Logs
    {
        private static readonly string LogPath;
        private static readonly SemaphoreSlim LogSemaphore = new SemaphoreSlim(1, 1);

        static Logs()
        {
            string fileName = ConfigurationManager.AppSettings["LogFileName"]?.ToString() ?? "Logs\\HotelMasterProSystem.log";
            string directory = Path.GetDirectoryName(fileName);

            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            LogPath = fileName;
        }

        public static Task LogInformationAsync(string message) { return WriteLogAsync("- INFO", message); }

        public static Task LogWarningAsync(string message) { return WriteLogAsync("- WARN", message); }

        public static Task LogErrorAsync(string message) { return WriteLogAsync("- ERROR", message); }

        public static Task LogUserActivityAsync(string username, string activity) { return WriteLogAsync("USER_ACTIVITY", $"User: {username} - {activity}"); }
        private static async Task WriteLogAsync(string level, string message)
        {
            await LogSemaphore.WaitAsync();
            try
            {
                string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}" + Environment.NewLine;

                using (var writer = new StreamWriter(LogPath, append: true))
                {
                    await writer.WriteAsync(logEntry);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Logging failed: {ex.Message}");
            }
            finally
            {
                //prevents deadlocks
                LogSemaphore.Release();
            }
        }
        public static async Task LogTransactionAsync(string operation, bool success, string details = "")
        {
            string status = success ? "SUCCESS" : "FAILED";
            string message = $"Transaction [{operation}] - {status}";
            if (!string.IsNullOrEmpty(details))
            {
                message += $" - {details}";
            }
            await WriteLogAsync("TRANSACTION", message);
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
                        LogInformationAsync("Log file archived and new log started");
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine($"Failed to clear old logs: {ex.Message}"); }
        }
    }
}
