using System;
using System.Collections.Generic;
using System.Data;
using Npgsql;
using RJCodeUI_M1.Models;

namespace RJCodeUI_M1.Data
{
    /// <summary>
    /// Acceso a datos para métricas, estadísticas y series de gráficos del Dashboard.
    /// </summary>
    public class DashboardData
    {
        /// <summary>
        /// Obtiene la lista de departamentos para el combo de filtro.
        /// </summary>
        public List<DepartmentFilterItem> GetDepartmentsForFilter()
        {
            var list = new List<DepartmentFilterItem>();
            list.Add(new DepartmentFilterItem { Id = 0, Name = "Todos los Departamentos" });

            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    const string sql = "SELECT iddepartamento, nombre FROM departamento WHERE activo = true ORDER BY nombre;";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new DepartmentFilterItem
                            {
                                Id = Convert.ToInt32(reader["iddepartamento"]),
                                Name = reader["nombre"].ToString()
                            });
                        }
                    }
                }
            }
            catch
            {
                // Fallback si la BD no responde
            }

            return list;
        }

        /// <summary>
        /// Obtiene todas las métricas, KPIs y series de gráficos para el Dashboard.
        /// </summary>
        /// <param name="periodIndex">0: Todo el Historial, 1: Este Año (2026), 2: Últimos 12 Meses, 3: Este Mes (Agosto 2026), 4: Año 2025</param>
        /// <param name="departmentId">0 para todos, o ID de departamento específico</param>
        public DashboardMetrics GetDashboardMetrics(int periodIndex = 0, int departmentId = 0)
        {
            var metrics = new DashboardMetrics();

            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    // 1. Cargar KPIs Principales
                    LoadKpis(conn, metrics, departmentId);

                    // 2. Cargar Gráfico 1: Tendencia de Marcaciones (Área)
                    LoadAttendanceTrend(conn, metrics, periodIndex, departmentId);

                    // 3. Cargar Gráfico 2: Marcaciones por Biométrico (Dona)
                    LoadPunchesByDevice(conn, metrics, periodIndex, departmentId);

                    // 4. Cargar Gráfico 3: Comparativa 2025 vs 2026 (Líneas Multiserie)
                    LoadYearComparison(conn, metrics, departmentId);

                    // 5. Cargar Gráfico 4: Top Departamentos (Barras)
                    LoadTopDepartments(conn, metrics);
                }
            }
            catch (Exception ex)
            {
                // Si ocurre algún fallo de conexión, retornar métricas vacías con fallback seguro
                System.Diagnostics.Debug.WriteLine("Dashboard Data Error: " + ex.Message);
            }

            return metrics;
        }

        private void LoadKpis(NpgsqlConnection conn, DashboardMetrics metrics, int departmentId)
        {
            // Total Empleados
            string empSql = departmentId > 0
                ? "SELECT COUNT(*) FROM empleado WHERE iddepartamento = @deptId AND habilitado = true;"
                : "SELECT COUNT(*) FROM empleado WHERE habilitado = true;";

            using (var cmd = new NpgsqlCommand(empSql, conn))
            {
                if (departmentId > 0) cmd.Parameters.AddWithValue("@deptId", departmentId);
                metrics.TotalEmployees = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
            }

            // Total Biométricos
            using (var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM biometrico WHERE activo = true;", conn))
            {
                metrics.TotalDevices = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
            }

            // Total Departamentos
            using (var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM departamento WHERE activo = true;", conn))
            {
                metrics.TotalDepartments = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
            }

            // Total Marcaciones
            string punchSql = departmentId > 0
                ? @"SELECT COUNT(*) FROM asistencia a 
                    INNER JOIN empleado e ON a.idempleado = e.idempleado 
                    WHERE e.iddepartamento = @deptId;"
                : "SELECT COUNT(*) FROM asistencia;";

            using (var cmd = new NpgsqlCommand(punchSql, conn))
            {
                if (departmentId > 0) cmd.Parameters.AddWithValue("@deptId", departmentId);
                metrics.TotalPunches = Convert.ToInt64(cmd.ExecuteScalar() ?? 0);
            }

            // Marcaciones de Este Mes (Agosto 2026)
            string monthSql = departmentId > 0
                ? @"SELECT COUNT(*) FROM asistencia a 
                    INNER JOIN empleado e ON a.idempleado = e.idempleado 
                    WHERE e.iddepartamento = @deptId 
                      AND a.fecha_hora >= '2026-08-01' AND a.fecha_hora <= '2026-08-31 23:59:59';"
                : "SELECT COUNT(*) FROM asistencia WHERE fecha_hora >= '2026-08-01' AND fecha_hora <= '2026-08-31 23:59:59';";

            using (var cmd = new NpgsqlCommand(monthSql, conn))
            {
                if (departmentId > 0) cmd.Parameters.AddWithValue("@deptId", departmentId);
                metrics.MonthPunches = Convert.ToInt64(cmd.ExecuteScalar() ?? 0);
            }
        }

        private void LoadAttendanceTrend(NpgsqlConnection conn, DashboardMetrics metrics, int periodIndex, int departmentId)
        {
            string dateFilter = "a.fecha_hora >= '2025-01-01' AND a.fecha_hora <= '2026-08-31 23:59:59'";

            switch (periodIndex)
            {
                case 1: // Este Año (2026)
                    dateFilter = "a.fecha_hora >= '2026-01-01' AND a.fecha_hora <= '2026-08-31 23:59:59'";
                    break;
                case 2: // Últimos 12 meses
                    dateFilter = "a.fecha_hora >= '2025-09-01' AND a.fecha_hora <= '2026-08-31 23:59:59'";
                    break;
                case 3: // Este mes (Agosto 2026)
                    dateFilter = "a.fecha_hora >= '2026-08-01' AND a.fecha_hora <= '2026-08-31 23:59:59'";
                    break;
                case 4: // Año 2025
                    dateFilter = "a.fecha_hora >= '2025-01-01' AND a.fecha_hora <= '2025-12-31 23:59:59'";
                    break;
                case 0: // Todo el Historial
                default:
                    dateFilter = "a.fecha_hora >= '2024-01-01' AND a.fecha_hora <= '2026-08-31 23:59:59'";
                    break;
            }

            string sql;
            if (periodIndex == 3) // Si es "Este Mes", agrupar por día
            {
                sql = departmentId > 0
                    ? $@"SELECT TO_CHAR(a.fecha_hora, 'DD/MM') AS periodo, COUNT(*) AS total 
                         FROM asistencia a 
                         INNER JOIN empleado e ON a.idempleado = e.idempleado 
                         WHERE {dateFilter} AND e.iddepartamento = @deptId 
                         GROUP BY TO_CHAR(a.fecha_hora, 'DD/MM'), EXTRACT(DAY FROM a.fecha_hora) 
                         ORDER BY EXTRACT(DAY FROM a.fecha_hora);"
                    : $@"SELECT TO_CHAR(a.fecha_hora, 'DD/MM') AS periodo, COUNT(*) AS total 
                         FROM asistencia a 
                         WHERE {dateFilter} 
                         GROUP BY TO_CHAR(a.fecha_hora, 'DD/MM'), EXTRACT(DAY FROM a.fecha_hora) 
                         ORDER BY EXTRACT(DAY FROM a.fecha_hora);";
            }
            else // Agrupar por mes (YYYY-MM)
            {
                sql = departmentId > 0
                    ? $@"SELECT TO_CHAR(a.fecha_hora, 'YYYY-MM') AS periodo, COUNT(*) AS total 
                         FROM asistencia a 
                         INNER JOIN empleado e ON a.idempleado = e.idempleado 
                         WHERE {dateFilter} AND e.iddepartamento = @deptId 
                         GROUP BY periodo 
                         ORDER BY periodo;"
                    : $@"SELECT TO_CHAR(a.fecha_hora, 'YYYY-MM') AS periodo, COUNT(*) AS total 
                         FROM asistencia a 
                         WHERE {dateFilter} 
                         GROUP BY periodo 
                         ORDER BY periodo;";
            }

            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                if (departmentId > 0) cmd.Parameters.AddWithValue("@deptId", departmentId);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        metrics.AttendanceTrendList.Add(new ChartItem(
                            reader["periodo"].ToString(),
                            Convert.ToDouble(reader["total"])
                        ));
                    }
                }
            }
        }

        private void LoadPunchesByDevice(NpgsqlConnection conn, DashboardMetrics metrics, int periodIndex, int departmentId)
        {
            string sql = departmentId > 0
                ? @"SELECT COALESCE(a.nombre_biometrico, 'Terminal ' || a.idbiometrico::text) AS dispositivo, COUNT(*) AS total
                    FROM asistencia a
                    INNER JOIN empleado e ON a.idempleado = e.idempleado
                    WHERE e.iddepartamento = @deptId
                    GROUP BY dispositivo
                    ORDER BY total DESC;"
                : @"SELECT COALESCE(nombre_biometrico, 'Terminal ' || idbiometrico::text) AS dispositivo, COUNT(*) AS total
                    FROM asistencia
                    GROUP BY dispositivo
                    ORDER BY total DESC;";

            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                if (departmentId > 0) cmd.Parameters.AddWithValue("@deptId", departmentId);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        metrics.PunchesByDeviceList.Add(new ChartItem(
                            reader["dispositivo"].ToString(),
                            Convert.ToDouble(reader["total"])
                        ));
                    }
                }
            }
        }

        private void LoadYearComparison(NpgsqlConnection conn, DashboardMetrics metrics, int departmentId)
        {
            string[] monthNames = { "Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic" };
            var data2025 = new double[12];
            var data2026 = new double[12];

            string sql = departmentId > 0
                ? @"SELECT EXTRACT(YEAR FROM a.fecha_hora)::int AS anio, EXTRACT(MONTH FROM a.fecha_hora)::int AS mes, COUNT(*) AS total
                    FROM asistencia a
                    INNER JOIN empleado e ON a.idempleado = e.idempleado
                    WHERE a.fecha_hora >= '2025-01-01' AND a.fecha_hora <= '2026-12-31 23:59:59'
                      AND e.iddepartamento = @deptId
                    GROUP BY anio, mes
                    ORDER BY anio, mes;"
                : @"SELECT EXTRACT(YEAR FROM fecha_hora)::int AS anio, EXTRACT(MONTH FROM fecha_hora)::int AS mes, COUNT(*) AS total
                    FROM asistencia
                    WHERE fecha_hora >= '2025-01-01' AND fecha_hora <= '2026-12-31 23:59:59'
                    GROUP BY anio, mes
                    ORDER BY anio, mes;";

            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                if (departmentId > 0) cmd.Parameters.AddWithValue("@deptId", departmentId);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int year = Convert.ToInt32(reader["anio"]);
                        int month = Convert.ToInt32(reader["mes"]);
                        double total = Convert.ToDouble(reader["total"]);

                        if (month >= 1 && month <= 12)
                        {
                            if (year == 2025) data2025[month - 1] = total;
                            if (year == 2026) data2026[month - 1] = total;
                        }
                    }
                }
            }

            for (int i = 0; i < 12; i++)
            {
                metrics.YearComparisonList.Add(new YearComparisonItem
                {
                    MonthName = monthNames[i],
                    Year2025 = data2025[i],
                    Year2026 = data2026[i]
                });
            }
        }

        private void LoadTopDepartments(NpgsqlConnection conn, DashboardMetrics metrics)
        {
            const string sql = @"
                SELECT COALESCE(d.nombre, 'Sin Asignar') AS depto, COUNT(e.idempleado) AS personal
                FROM empleado e
                LEFT JOIN departamento d ON e.iddepartamento = d.iddepartamento
                WHERE e.habilitado = true
                GROUP BY d.nombre
                ORDER BY personal DESC
                LIMIT 5;";

            using (var cmd = new NpgsqlCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    metrics.TopDepartmentsList.Add(new ChartItem(
                        reader["depto"].ToString(),
                        Convert.ToDouble(reader["personal"])
                    ));
                }
            }
        }
    }
}
