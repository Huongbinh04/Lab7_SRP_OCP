using System;

namespace SRP_OCP
{
    public class DatabaseLogger : ILogger
    {
        public void Log(string message)
        {
            // Log the message to a database
            Console.WriteLine($"Logging to database: {message}");
        }
    }
}
