using MarketOtomasyon.Data;
using MarketOtomasyon.Models;

namespace MarketOtomasyon.Services
{
    public static class LogService
    {
        public static void LogInfo(string message, int? userId = null)
        {
            LogMessage("Info", message, userId);
        }

        public static void LogError(string message, int? userId = null)
        {
            LogMessage("Error", message, userId);
        }

        public static void LogWarning(string message, int? userId = null)
        {
            LogMessage("Warning", message, userId);
        }

        public static void LogActivity(int userId, string message)
        {
            LogMessage("Activity", message, userId);
        }

        private static void LogMessage(string logType, string message, int? userId = null)
        {
            try
            {
                using var context = new MarketDbContext();
                var log = new Log
                {
                    LogType = logType,
                    Message = message,
                    UserId = userId,
                    Date = DateTime.Now
                };
                context.Logs.Add(log);
                context.SaveChanges();

                // Dosya tabanlı loglama
                var logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
                if (!Directory.Exists(logDirectory))
                    Directory.CreateDirectory(logDirectory);

                var logFile = Path.Combine(logDirectory, $"log_{DateTime.Now:yyyy-MM-dd}.txt");
                var logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{logType}] [User:{userId}] {message}";
                File.AppendAllText(logFile, logEntry + Environment.NewLine);
            }
            catch (Exception ex)
            {
                // Loglama hatası durumunda console'a yazdır
                Console.WriteLine($"Loglama hatası: {ex.Message}");
            }
        }
    }
}
