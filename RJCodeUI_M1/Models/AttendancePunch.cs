using System;

namespace RJCodeUI_M1.Models
{
    /// <summary>
    /// Representa un marcaje individual registrado en un terminal biométrico.
    /// </summary>
    public class AttendancePunch
    {
        public long Id { get; set; }
        public int? EmployeeId { get; set; }
        public string BiometricCode { get; set; }
        public string EmployeeName { get; set; }
        public DateTime Timestamp { get; set; }
        public int PunchType { get; set; }
        public int VerifyMethod { get; set; }
        public int? DeviceId { get; set; }
        public string DeviceName { get; set; }
        public string DeviceSerialNumber { get; set; }
        public decimal? Temperature { get; set; }
        public bool? WithMask { get; set; }

        public string DateText => Timestamp.ToString("dd/MM/yyyy");
        public string TimeText => Timestamp.ToString("hh:mm:ss tt");

        public string PunchTypeText
        {
            get
            {
                switch (PunchType)
                {
                    case 0:
                        if (Timestamp.TimeOfDay < new TimeSpan(11, 30, 0)) return "Entrada (Jornada)";
                        if (Timestamp.TimeOfDay >= new TimeSpan(11, 30, 0) && Timestamp.TimeOfDay <= new TimeSpan(13, 15, 0)) return "Salida a Almuerzo";
                        if (Timestamp.TimeOfDay > new TimeSpan(13, 15, 0) && Timestamp.TimeOfDay <= new TimeSpan(14, 30, 0)) return "Regreso de Almuerzo";
                        return "Salida (Jornada)";
                    case 1: return "Salida (Jornada)";
                    case 2: return "Salida a Almuerzo";
                    case 3: return "Regreso de Almuerzo";
                    case 4: return "Entrada Extra";
                    case 5: return "Salida Extra";
                    default: return "Marcación";
                }
            }
        }

        public string VerifyMethodText
        {
            get
            {
                switch (VerifyMethod)
                {
                    case 1: return "Huella Dactilar";
                    case 2: return "PIN / Clave";
                    case 3: return "Tarjeta RFID";
                    case 15: return "Reconocimiento Facial";
                    default: return "Biometría";
                }
            }
        }

        public string TemperatureText => Temperature.HasValue ? $"{Temperature.Value:F1} °C" : "--";
    }
}
