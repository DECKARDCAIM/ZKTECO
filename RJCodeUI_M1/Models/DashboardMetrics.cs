using System;
using System.Collections.Generic;

namespace RJCodeUI_M1.Models
{
    /// <summary>
    /// Modelos de datos para el Dashboard de Asistencias y Personal.
    /// </summary>
    public class DashboardMetrics
    {
        public int TotalEmployees { get; set; }
        public int TotalDevices { get; set; }
        public long TotalPunches { get; set; }
        public long MonthPunches { get; set; }
        public int TotalDepartments { get; set; }

        public List<ChartItem> AttendanceTrendList { get; set; }
        public List<ChartItem> PunchesByDeviceList { get; set; }
        public List<YearComparisonItem> YearComparisonList { get; set; }
        public List<ChartItem> TopDepartmentsList { get; set; }

        public DashboardMetrics()
        {
            AttendanceTrendList = new List<ChartItem>();
            PunchesByDeviceList = new List<ChartItem>();
            YearComparisonList = new List<YearComparisonItem>();
            TopDepartmentsList = new List<ChartItem>();
        }
    }

    /// <summary>
    /// Elemento genérico para series de gráficos (Categoría/Fecha y Valor numérico).
    /// </summary>
    public class ChartItem
    {
        public string Category { get; set; }
        public double Value { get; set; }

        public ChartItem() { }

        public ChartItem(string category, double value)
        {
            Category = category;
            Value = value;
        }
    }

    /// <summary>
    /// Elemento para comparativa de asistencias entre años (2025 vs 2026).
    /// </summary>
    public class YearComparisonItem
    {
        public string MonthName { get; set; }
        public double Year2025 { get; set; }
        public double Year2026 { get; set; }
    }

    /// <summary>
    /// Elemento para combo de filtro de departamentos.
    /// </summary>
    public class DepartmentFilterItem
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }
}
