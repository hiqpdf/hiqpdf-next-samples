using System;
using System.Collections.Generic;
using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Models
{
    // Demo application state kept for the application lifetime: the serial number applied by every
    // demo page and the last renderer process replacements shown on the Persistent Renderer Process page
    public static class DemoSettings
    {
        private static readonly object eventsLock = new object();
        private static readonly List<string> restartEvents = new List<string>();
        private const int MaxRestartEvents = 20;

        // The key applied before each conversion. Empty means demo mode
        public static string SerialNumber { get; set; } = "YCgJMTAE-BiwJAhIB-EhlWTlBA-UEBRQFBA-U1FOUVJO-WVlZWQ==";

        static DemoSettings()
        {
            GlobalSettings.PersistentRendererRestarted += (sender, e) =>
            {
                lock (eventsLock)
                {
                    restartEvents.Insert(0, $"{DateTime.Now:HH:mm:ss}  process replaced, reason {e.Reason}, new process id {e.ProcessId}");
                    if (restartEvents.Count > MaxRestartEvents)
                        restartEvents.RemoveAt(restartEvents.Count - 1);
                }
            };
        }

        public static void ApplySerialNumber()
        {
            Licensing.SerialNumber = string.IsNullOrWhiteSpace(SerialNumber) ? null : SerialNumber.Trim();
        }

        public static IReadOnlyList<string> RestartEvents
        {
            get { lock (eventsLock) { return restartEvents.ToArray(); } }
        }
    }
}
