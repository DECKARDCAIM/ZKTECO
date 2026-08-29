using System;
using System.Collections.Generic;

namespace RJCodeUI_M1.Models
{
    /// <summary>
    /// Resumen estadístico y detalle completo de asistencias de un colaborador.
    /// </summary>
    public class EmployeeAttendanceSummary
    {
        public Employee Employee { get; set; }
        public int TotalPunches { get; set; }
        public int TotalDaysWorked { get; set; }
        public int OnTimeDays { get; set; }
        public int LateDays { get; set; }
        public int EarlyLeaves { get; set; }
        public double PunctualityRate { get; set; }
        public List<AttendancePunch> Punches { get; set; }
        public Dictionary<string, int> MonthlyCounts { get; set; }

        public EmployeeAttendanceSummary()
        {
            Punches = new List<AttendancePunch>();
            MonthlyCounts = new Dictionary<string, int>();
        }
    }
}
