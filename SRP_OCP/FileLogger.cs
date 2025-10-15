using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRP_OCP
{
    public class FileLogger: ILogger
    {
        public void Log(string message)
        {
            // Log the message to a file
            Console.WriteLine($"Logging to file: {message}");
        }
    }
    
    }
