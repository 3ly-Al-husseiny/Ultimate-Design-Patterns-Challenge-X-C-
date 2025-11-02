using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Ultimate_design_patterns_Challenge
{
    public class Logger
    {
        private static Logger instance;
        private Logger() { }

        public static Logger getInstance() 
        {
            if (instance == null)
            {
                // Double-checked locking to ensure thread safety
                // lock --> thread synchronization keyword
                // lock ensures that only one thread can access the block of code at a time
                lock (typeof(Logger))
                {
                    if (instance == null)
                    {
                        instance = new Logger();
                    }
                }
            }
            return instance;
        }

        public void logDebug(string message)
        {
            log(LogLevel.DEBUG, message);
        }

        public void logInfo(string message)
        {
            log(LogLevel.INFO, message);
        }

        public void logWarn(string message)
        {
            log(LogLevel.WARN, message);
        }

        public void logError(string message)
        {
            log(LogLevel.ERROR, message);
        }

        private void log(LogLevel level, string message)
        {
            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}");
        }
    }
}
