namespace SecureUserApp
{
    public static class Logger
    {
        private static string logFilePath = "application_log.txt";

        public static void Log(string message)
        {
            string logEntry = $"[{DateTime.Now}] {message}{Environment.NewLine}";
            File.AppendAllText(logFilePath, logEntry);
        }
    }
}