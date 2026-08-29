using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Npgsql;
using RJCodeUI_M1.Models;

namespace RJCodeUI_M1.Data
{
    /// <summary>
    /// Acceso a datos para reportes de asistencia y marcaciones de personal.
    /// </summary>
    public class ReportData
    {
        private readonly EmployeeData employeeData = new EmployeeData();

        /// <summary>
        /// Obtiene la última fecha disponible con marcajes en la base de datos.
        /// </summary>
        public DateTime GetLatestAvailableDate()
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    const string sql = "SELECT MAX(DATE(fecha_hora)) FROM asistencia;";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            return Convert.ToDateTime(result);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in GetLatestAvailableDate: " + ex.Message);
            }

            return DateTime.Today;
        }

        /// <summary>
        /// Obtiene la lista de asistencia consolidada por empleado para una fecha dada.
        /// </summary>
        public List<DailyAttendanceRecord> GetDailyAttendance(DateTime date, string search = null, string department = null, string status = null)
        {
            var records = new List<DailyAttendanceRecord>();

            try
            {
                // 1. Obtener empleados activos
                var employees = employeeData.GetEmployees(null, "Activos");

                // 2. Obtener marcaciones del día
                DateTime startOfDay = date.Date;
                DateTime endOfDay = date.Date.AddDays(1);

                var punchesByEmployee = new Dictionary<int, List<AttendancePunch>>();

                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    const string sql = @"
                        SELECT a.idasistencia, 
                               a.idempleado, 
                               a.codigo_biometrico, 
                               a.nombre_empleado, 
                               a.fecha_hora, 
                               a.tipo_marcacion, 
                               a.metodo_verificacion, 
                               a.idbiometrico, 
                               COALESCE(b.nombre, a.nombre_biometrico, 'Terminal') AS nombre_biometrico,
                               a.temperatura
                        FROM asistencia a
                        LEFT JOIN biometrico b ON a.idbiometrico = b.idbiometrico
                        WHERE a.fecha_hora >= @start AND a.fecha_hora < @end
                        ORDER BY a.fecha_hora ASC;";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@start", startOfDay);
                        cmd.Parameters.AddWithValue("@end", endOfDay);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int? empId = reader["idempleado"] != DBNull.Value ? Convert.ToInt32(reader["idempleado"]) : (int?)null;
                                string pin = reader["codigo_biometrico"].ToString();

                                if (!empId.HasValue)
                                {
                                    var match = employees.FirstOrDefault(e => e.BiometricCode == pin);
                                    if (match != null) empId = match.Id;
                                }

                                if (empId.HasValue)
                                {
                                    if (!punchesByEmployee.ContainsKey(empId.Value))
                                    {
                                        punchesByEmployee[empId.Value] = new List<AttendancePunch>();
                                    }

                                    punchesByEmployee[empId.Value].Add(new AttendancePunch
                                    {
                                        Id = Convert.ToInt64(reader["idasistencia"]),
                                        EmployeeId = empId.Value,
                                        BiometricCode = pin,
                                        Timestamp = Convert.ToDateTime(reader["fecha_hora"]),
                                        PunchType = Convert.ToInt32(reader["tipo_marcacion"]),
                                        VerifyMethod = Convert.ToInt32(reader["metodo_verificacion"]),
                                        DeviceName = reader["nombre_biometrico"].ToString()
                                    });
                                }
                            }
                        }
                    }
                }

                // 3. Procesar asistencia de cada empleado
                foreach (var emp in employees)
                {
                    var record = new DailyAttendanceRecord
                    {
                        BiometricCode = emp.BiometricCode,
                        EmployeeId = emp.Id,
                        EmployeeName = emp.FullName,
                        Department = emp.Department,
                        Date = date
                    };

                    if (punchesByEmployee.TryGetValue(emp.Id, out var punches) && punches.Count > 0)
                    {
                        var sorted = punches.OrderBy(p => p.Timestamp).ToList();
                        record.CheckInTime = sorted.First().Timestamp;
                        record.DeviceName = sorted.First().DeviceName;

                        if (sorted.Count > 1)
                        {
                            var last = sorted.Last().Timestamp;
                            if ((last - record.CheckInTime.Value).TotalMinutes >= 30)
                            {
                                record.CheckOutTime = last;
                            }
                        }

                        // Almuerzo: salida (11:30 - 13:15) y regreso (13:15 - 14:30)
                        foreach (var p in sorted)
                        {
                            var timeOfDay = p.Timestamp.TimeOfDay;
                            if (timeOfDay >= new TimeSpan(11, 30, 0) && timeOfDay <= new TimeSpan(13, 15, 0))
                            {
                                if (!record.LunchOutTime.HasValue && p.Timestamp != record.CheckInTime)
                                    record.LunchOutTime = p.Timestamp;
                            }
                            else if (timeOfDay > new TimeSpan(13, 15, 0) && timeOfDay <= new TimeSpan(14, 30, 0))
                            {
                                if (!record.LunchInTime.HasValue && p.Timestamp != record.CheckOutTime)
                                    record.LunchInTime = p.Timestamp;
                            }
                        }

                        // Cálculo de horas trabajadas
                        if (record.CheckInTime.HasValue && record.CheckOutTime.HasValue)
                        {
                            var span = record.CheckOutTime.Value - record.CheckInTime.Value;
                            if (record.LunchOutTime.HasValue && record.LunchInTime.HasValue && record.LunchInTime > record.LunchOutTime)
                            {
                                var lunchSpan = record.LunchInTime.Value - record.LunchOutTime.Value;
                                span = span.Subtract(lunchSpan);
                            }
                            record.TotalWorkedHours = span > TimeSpan.Zero ? span : TimeSpan.Zero;
                        }

                        // Estado de puntualidad (Entrada esperada: 08:00 con 5 min tolerancia)
                        if (record.CheckInTime.Value.TimeOfDay > new TimeSpan(8, 5, 0))
                        {
                            record.Status = "Retardo";
                        }
                        else if (!record.CheckOutTime.HasValue)
                        {
                            record.Status = "Incompleto";
                        }
                        else
                        {
                            record.Status = "A Tiempo";
                        }
                    }
                    else
                    {
                        record.Status = "Ausente";
                    }

                    // Filtros
                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        string s = search.Trim().ToLower();
                        if (!record.EmployeeName.ToLower().Contains(s) &&
                            !record.BiometricCode.ToLower().Contains(s) &&
                            !record.Department.ToLower().Contains(s))
                        {
                            continue;
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(department) && department != "Todos los Departamentos" && department != "Todos")
                    {
                        if (!string.Equals(record.Department, department, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(status) && status != "Todos")
                    {
                        if (!string.Equals(record.Status, status, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }
                    }

                    records.Add(record);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in GetDailyAttendance: " + ex.Message);
            }

            return records;
        }

        /// <summary>
        /// Obtiene todas las marcaciones históricas de un colaborador.
        /// </summary>
        public List<AttendancePunch> GetEmployeePunches(int employeeId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var list = new List<AttendancePunch>();

            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                        SELECT a.idasistencia, 
                               a.idempleado, 
                               a.codigo_biometrico, 
                               COALESCE(e.nombre_completo, a.nombre_empleado, '') AS nombre_empleado,
                               a.fecha_hora, 
                               a.tipo_marcacion, 
                               a.metodo_verificacion, 
                               a.idbiometrico, 
                               COALESCE(b.nombre, a.nombre_biometrico, 'Terminal Biométrico') AS nombre_biometrico,
                               a.numero_serie_biometrico,
                               a.temperatura,
                               a.con_mascarilla
                        FROM asistencia a
                        LEFT JOIN empleado e ON a.idempleado = e.idempleado
                        LEFT JOIN biometrico b ON a.idbiometrico = b.idbiometrico
                        WHERE a.idempleado = @empId";

                    if (startDate.HasValue)
                    {
                        sql += " AND a.fecha_hora >= @start";
                    }
                    if (endDate.HasValue)
                    {
                        sql += " AND a.fecha_hora < @end";
                    }

                    sql += " ORDER BY a.fecha_hora DESC LIMIT 500;";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@empId", employeeId);
                        if (startDate.HasValue) cmd.Parameters.AddWithValue("@start", startDate.Value.Date);
                        if (endDate.HasValue) cmd.Parameters.AddWithValue("@end", endDate.Value.Date.AddDays(1));

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new AttendancePunch
                                {
                                    Id = Convert.ToInt64(reader["idasistencia"]),
                                    EmployeeId = employeeId,
                                    BiometricCode = reader["codigo_biometrico"].ToString(),
                                    EmployeeName = reader["nombre_empleado"].ToString(),
                                    Timestamp = Convert.ToDateTime(reader["fecha_hora"]),
                                    PunchType = Convert.ToInt32(reader["tipo_marcacion"]),
                                    VerifyMethod = Convert.ToInt32(reader["metodo_verificacion"]),
                                    DeviceId = reader["idbiometrico"] != DBNull.Value ? Convert.ToInt32(reader["idbiometrico"]) : (int?)null,
                                    DeviceName = reader["nombre_biometrico"].ToString(),
                                    DeviceSerialNumber = reader["numero_serie_biometrico"] != DBNull.Value ? reader["numero_serie_biometrico"].ToString() : "",
                                    Temperature = reader["temperatura"] != DBNull.Value ? Convert.ToDecimal(reader["temperatura"]) : (decimal?)null,
                                    WithMask = reader["con_mascarilla"] != DBNull.Value ? Convert.ToBoolean(reader["con_mascarilla"]) : (bool?)null
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in GetEmployeePunches: " + ex.Message);
            }

            return list;
        }

        /// <summary>
        /// Obtiene el resumen consolidado de asistencias y estadísticas de un colaborador.
        /// </summary>
        public EmployeeAttendanceSummary GetEmployeeAttendanceSummary(int employeeId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var summary = new EmployeeAttendanceSummary();
            var employees = employeeData.GetEmployees();
            summary.Employee = employees.FirstOrDefault(e => e.Id == employeeId);

            var punches = GetEmployeePunches(employeeId, startDate, endDate);
            summary.Punches = punches;
            summary.TotalPunches = punches.Count;

            // Agrupar por día para evaluar puntualidad
            var punchesByDay = punches.GroupBy(p => p.Timestamp.Date).ToList();
            summary.TotalDaysWorked = punchesByDay.Count;

            int onTime = 0;
            int late = 0;
            int incomplete = 0;

            foreach (var day in punchesByDay)
            {
                var earliest = day.OrderBy(p => p.Timestamp).First().Timestamp;
                if (earliest.TimeOfDay <= new TimeSpan(8, 5, 0))
                {
                    onTime++;
                }
                else
                {
                    late++;
                }

                if (day.Count() < 2) incomplete++;

                // Agrupación mensual para gráficas
                string monthKey = day.Key.ToString("MMM yyyy");
                if (!summary.MonthlyCounts.ContainsKey(monthKey)) summary.MonthlyCounts[monthKey] = 0;
                summary.MonthlyCounts[monthKey] += day.Count();
            }

            summary.OnTimeDays = onTime;
            summary.LateDays = late;
            summary.EarlyLeaves = incomplete;
            summary.PunctualityRate = summary.TotalDaysWorked > 0 ? Math.Round((double)onTime / summary.TotalDaysWorked * 100.0, 1) : 100.0;

            return summary;
        }
    }
}
