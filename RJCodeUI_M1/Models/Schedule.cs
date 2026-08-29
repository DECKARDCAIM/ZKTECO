using System;

namespace RJCodeUI_M1.Models
{
    /// <summary>
    /// Representa un horario de trabajo / jornada laboral.
    /// </summary>
    public class Schedule
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string CheckInTime { get; set; }
        public string CheckOutTime { get; set; }
        public int ToleranceMin { get; set; }
        public int DurationMin { get; set; }
        public string ScheduleType { get; set; }
        public bool IsActive { get; set; }

        public string ActiveText => IsActive ? "Activo" : "Inactivo";
        public string DurationText => DurationMin > 0 ? $"{(DurationMin / 60)} hrs {(DurationMin % 60 > 0 ? (DurationMin % 60) + " min" : "")}" : "0 hrs";

        public Schedule()
        {
            ToleranceMin = 15;
            DurationMin = 480;
            ScheduleType = "Regular";
            IsActive = true;
        }
    }
}
