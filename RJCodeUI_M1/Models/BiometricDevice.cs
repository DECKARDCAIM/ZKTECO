using System;

namespace RJCodeUI_M1.Models
{
    /// <summary>
    /// Representa un reloj biométrico o terminal de asistencia ZKTeco.
    /// </summary>
    public class BiometricDevice
    {
        public int Id { get; set; }
        public string SerialNumber { get; set; }
        public string Name { get; set; }
        public string IpAddress { get; set; }
        public int Port { get; set; }
        public int CommKey { get; set; }
        public string Location { get; set; }
        public string Model { get; set; }
        public string ConnectionStatus { get; set; }
        public DateTime? LastSync { get; set; }
        public bool IsActive { get; set; }
        public long TotalPunches { get; set; }

        public string ActiveText => IsActive ? "Activo" : "Inactivo";
        public string LastSyncText => LastSync.HasValue ? LastSync.Value.ToString("dd/MM/yyyy HH:mm") : "Nunca";

        public BiometricDevice()
        {
            Port = 4370;
            CommKey = 0;
            ConnectionStatus = "Desconectado";
            IsActive = true;
        }
    }
}
