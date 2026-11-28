using System;
using System.Collections.Generic;

namespace SpaceDuel.Singleton
{
    public class CaptainsLog
    {
        private static CaptainsLog instance = null;
        private static readonly object padlock = new object();

        private List<string> _entries;

        private CaptainsLog()
        {
            _entries = new List<string>();
        }

        public static CaptainsLog GetInstance()
        {
            lock (padlock)
            {
                if (CaptainsLog.instance == null)
                {
                    instance = new CaptainsLog();
                }

                return instance;
            }
        }

        public int EntryCount
        {
            get { return _entries.Count; }
        }

        public void Log(string message)
        {
            _entries.Add($"[{DateTime.Now:HH:mm:ss}] {message}");
            Console.WriteLine("  * " + message);
        }

        public void Print()
        {
            for (int i = 0; i < _entries.Count; i++)
            {
                Console.WriteLine($"#{i + 1:00} {_entries[i]}");
            }
        }
    }
}
