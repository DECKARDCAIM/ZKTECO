using System;

namespace RJCodeUI_M1.Models
{
    /// <summary>
    /// Representa el detalle diario o asignación de horario dentro de un turno.
    /// </summary>
    public class ShiftDetail
    {
        public int Id { get; set; }
        public int ShiftId { get; set; }
        public string ShiftName { get; set; }
        public int DayIndex { get; set; }
        public string DayName { get; set; }
        public int? ScheduleId { get; set; }
        public string ScheduleName { get; set; }
        public string CheckInTime { get; set; }
        public string CheckOutTime { get; set; }

        public static string GetDayName(int dayIndex)
        {
            switch (dayIndex)
            {
                case 0: return "Domingo";
                case 1: return "Lunes";
                case 2: return "Martes";
                case 3: return "Miércoles";
                case 4: return "Jueves";
                case 5: return "Viernes";
                case 6: return "Sábado";
                default: return "Día " + dayIndex;
            }
        }
    }
}
