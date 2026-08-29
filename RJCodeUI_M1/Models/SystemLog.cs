using System;

namespace RJCodeUI_M1.Models
{
    /// <summary>
    /// Representa un registro de auditoría o evento del sistema.
    /// </summary>
    public class SystemLog
    {
        public int Id { get; set; }
        public DateTime Timestamp { get; set; }
        public string EventType { get; set; }
        public string Module { get; set; }
        public string Message { get; set; }

        public string TimestampText => Timestamp.ToString("dd/MM/yyyy HH:mm:ss");

        public SystemLog()
        {
            Timestamp = DateTime.Now;
            EventType = "INFO";
            Module = "Sistema";
        }
    }
}
