using System;

namespace RJCodeUI_M1.Models
{
    /// <summary>
    /// Representa el consolidado diario de asistencia y marcajes de un empleado.
    /// </summary>
    public class DailyAttendanceRecord
    {
        public string BiometricCode { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string Department { get; set; }
        public DateTime Date { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? LunchOutTime { get; set; }
        public DateTime? LunchInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public TimeSpan TotalWorkedHours { get; set; }
        public string Status { get; set; }
        public string DeviceName { get; set; }

        public string DateText => Date.ToString("dd/MM/yyyy");
        public string CheckInText => CheckInTime.HasValue ? CheckInTime.Value.ToString("hh:mm:ss tt") : "--:--";
        public string LunchOutText => LunchOutTime.HasValue ? LunchOutTime.Value.ToString("hh:mm:ss tt") : "--:--";
        public string LunchInText => LunchInTime.HasValue ? LunchInTime.Value.ToString("hh:mm:ss tt") : "--:--";
        public string CheckOutText => CheckOutTime.HasValue ? CheckOutTime.Value.ToString("hh:mm:ss tt") : "--:--";
        public string WorkedHoursText => TotalWorkedHours.TotalMinutes > 0 ? $"{(int)TotalWorkedHours.TotalHours}h {TotalWorkedHours.Minutes:D2}m" : "--";

        public DailyAttendanceRecord()
        {
            Status = "Ausente";
        }
    }
}
