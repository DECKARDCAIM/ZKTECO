using System;
using System.Collections.Generic;
using System.Data;
using Npgsql;
using RJCodeUI_M1.Models;

namespace RJCodeUI_M1.Data
{
    /// <summary>
    /// Acceso a datos para los módulos de mantenimiento: Departamentos, Horarios y Detalle de Turnos.
    /// </summary>
    public class MaintenanceData
    {
        #region -> Departamentos

        /// <summary>
        /// Obtiene la lista de departamentos con filtros opcionales de búsqueda y estado.
        /// </summary>
        public List<Department> GetDepartments(string search = null, string statusFilter = null)
        {
            var list = new List<Department>();

            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                        SELECT d.iddepartamento, 
                               d.codigo_departamento, 
                               d.nombre, 
                               d.iddepartamento_padre, 
                               p.nombre AS depto_padre,
                               d.activo,
                               (SELECT COUNT(*) FROM empleado e WHERE e.iddepartamento = d.iddepartamento) AS total_empleados
                        FROM departamento d
                        LEFT JOIN departamento p ON d.iddepartamento_padre = p.iddepartamento
                        WHERE 1=1";

                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        sql += @" AND (LOWER(d.nombre) LIKE LOWER(@search) 
                                   OR LOWER(COALESCE(d.codigo_departamento, '')) LIKE LOWER(@search)
                                   OR LOWER(COALESCE(p.nombre, '')) LIKE LOWER(@search))";
                    }

                    if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "Todos")
                    {
                        if (statusFilter == "Activos")
                            sql += " AND d.activo = true";
                        else if (statusFilter == "Inactivos")
                            sql += " AND d.activo = false";
                    }

                    sql += " ORDER BY d.iddepartamento ASC;";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(search))
                        {
                            cmd.Parameters.AddWithValue("@search", "%" + search.Trim() + "%");
                        }

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new Department
                                {
                                    Id = Convert.ToInt32(reader["iddepartamento"]),
                                    Code = reader["codigo_departamento"] != DBNull.Value ? reader["codigo_departamento"].ToString() : "",
                                    Name = reader["nombre"].ToString(),
                                    ParentId = reader["iddepartamento_padre"] != DBNull.Value ? Convert.ToInt32(reader["iddepartamento_padre"]) : (int?)null,
                                    ParentName = reader["depto_padre"] != DBNull.Value ? reader["depto_padre"].ToString() : "Principal",
                                    IsActive = Convert.ToBoolean(reader["activo"]),
                                    TotalEmployees = Convert.ToInt32(reader["total_empleados"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in GetDepartments: " + ex.Message);
            }

            return list;
        }

        public bool SetActiveDepartment(int id, bool active)
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    const string sql = "UPDATE departamento SET activo = @active WHERE iddepartamento = @id;";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@active", active);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in SetActiveDepartment: " + ex.Message);
                return false;
            }
        }

        public bool InsertDepartment(Department dept)
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    const string sql = @"
                        INSERT INTO departamento (iddepartamento, codigo_departamento, nombre, iddepartamento_padre, activo)
                        VALUES (
                            (SELECT COALESCE(MAX(iddepartamento), 0) + 1 FROM departamento), 
                            (SELECT (COALESCE(MAX(iddepartamento), 0) + 1)::text FROM departamento), 
                            @nombre, 
                            NULL, 
                            @activo
                        );";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@nombre", dept.Name.Trim());
                        cmd.Parameters.AddWithValue("@activo", dept.IsActive);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in InsertDepartment: " + ex.Message);
                return false;
            }
        }

        public bool UpdateDepartment(Department dept)
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    const string sql = @"
                        UPDATE departamento 
                        SET nombre = @nombre
                        WHERE iddepartamento = @id;";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", dept.Id);
                        cmd.Parameters.AddWithValue("@nombre", dept.Name.Trim());
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in UpdateDepartment: " + ex.Message);
                return false;
            }
        }

        #endregion

        #region -> Horarios

        /// <summary>
        /// Obtiene la lista de horarios laborales con filtros de búsqueda y estado.
        /// </summary>
        public List<Schedule> GetSchedules(string search = null, string statusFilter = null)
        {
            var list = new List<Schedule>();

            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                        SELECT idhorario, nombre, hora_entrada, tolerancia_entrada_min, duracion_min, hora_salida, tipo_horario, activo
                        FROM horario
                        WHERE 1=1";

                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        sql += @" AND (LOWER(nombre) LIKE LOWER(@search) 
                                   OR LOWER(COALESCE(tipo_horario, '')) LIKE LOWER(@search))";
                    }

                    if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "Todos")
                    {
                        if (statusFilter == "Activos")
                            sql += " AND activo = true";
                        else if (statusFilter == "Inactivos")
                            sql += " AND activo = false";
                    }

                    sql += " ORDER BY idhorario ASC;";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(search))
                        {
                            cmd.Parameters.AddWithValue("@search", "%" + search.Trim() + "%");
                        }

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string inTime = reader["hora_entrada"] != DBNull.Value ? reader["hora_entrada"].ToString() : "00:00";
                                string outTime = reader["hora_salida"] != DBNull.Value ? reader["hora_salida"].ToString() : "";
                                int durMin = reader["duracion_min"] != DBNull.Value ? Convert.ToInt32(reader["duracion_min"]) : 480;

                                // Si hora_salida no está definida, calcular a partir de hora_entrada + duracion_min
                                if (string.IsNullOrEmpty(outTime) && TimeSpan.TryParse(inTime, out TimeSpan inTs))
                                {
                                    outTime = inTs.Add(TimeSpan.FromMinutes(durMin)).ToString(@"hh\:mm");
                                }

                                list.Add(new Schedule
                                {
                                    Id = Convert.ToInt32(reader["idhorario"]),
                                    Name = reader["nombre"].ToString(),
                                    CheckInTime = inTime,
                                    CheckOutTime = outTime,
                                    ToleranceMin = reader["tolerancia_entrada_min"] != DBNull.Value ? Convert.ToInt32(reader["tolerancia_entrada_min"]) : 15,
                                    DurationMin = durMin,
                                    ScheduleType = reader["tipo_horario"] != DBNull.Value ? reader["tipo_horario"].ToString() : "Regular",
                                    IsActive = Convert.ToBoolean(reader["activo"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in GetSchedules: " + ex.Message);
            }

            return list;
        }

        public bool SetActiveSchedule(int id, bool active)
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    const string sql = "UPDATE horario SET activo = @active WHERE idhorario = @id;";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@active", active);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in SetActiveSchedule: " + ex.Message);
                return false;
            }
        }

        public bool InsertSchedule(Schedule sched)
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    const string sql = @"
                        INSERT INTO horario (idhorario, nombre, hora_entrada, tolerancia_entrada_min, duracion_min, hora_salida, tipo_horario, activo)
                        VALUES ((SELECT COALESCE(MAX(idhorario), 0) + 1 FROM horario), @nombre, @inTime::time, @tol, @dur, @outTime::time, @tipo, @activo);";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@nombre", sched.Name.Trim());
                        cmd.Parameters.AddWithValue("@inTime", sched.CheckInTime);
                        cmd.Parameters.AddWithValue("@tol", sched.ToleranceMin);
                        cmd.Parameters.AddWithValue("@dur", sched.DurationMin);
                        cmd.Parameters.AddWithValue("@outTime", (object)sched.CheckOutTime ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@tipo", sched.ScheduleType ?? "Regular");
                        cmd.Parameters.AddWithValue("@activo", sched.IsActive);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in InsertSchedule: " + ex.Message);
                return false;
            }
        }

        public bool UpdateSchedule(Schedule sched)
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    const string sql = @"
                        UPDATE horario 
                        SET nombre = @nombre,
                            hora_entrada = @inTime::time,
                            tolerancia_entrada_min = @tol,
                            duracion_min = @dur,
                            hora_salida = @outTime::time,
                            tipo_horario = @tipo
                        WHERE idhorario = @id;";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", sched.Id);
                        cmd.Parameters.AddWithValue("@nombre", sched.Name.Trim());
                        cmd.Parameters.AddWithValue("@inTime", sched.CheckInTime);
                        cmd.Parameters.AddWithValue("@tol", sched.ToleranceMin);
                        cmd.Parameters.AddWithValue("@dur", sched.DurationMin);
                        cmd.Parameters.AddWithValue("@outTime", (object)sched.CheckOutTime ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@tipo", sched.ScheduleType ?? "Regular");
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in UpdateSchedule: " + ex.Message);
                return false;
            }
        }

        #endregion

        #region -> Detalle de Turnos

        /// <summary>
        /// Obtiene los detalles de turnos asignados por día y horario.
        /// </summary>
        public List<ShiftDetail> GetShiftDetails(string search = null)
        {
            var list = new List<ShiftDetail>();

            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                        SELECT td.idturno_detalle, 
                               td.dia_indice, 
                               td.idturno, 
                               td.idhorario, 
                               h.nombre AS horario_nombre,
                               COALESCE(td.hora_entrada, h.hora_entrada) AS hora_in,
                               COALESCE(td.hora_salida, h.hora_salida) AS hora_out
                        FROM turno_detalle td
                        LEFT JOIN horario h ON td.idhorario = h.idhorario
                        WHERE 1=1";

                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        sql += @" AND (LOWER(COALESCE(h.nombre, '')) LIKE LOWER(@search))";
                    }

                    sql += " ORDER BY td.idturno ASC, td.dia_indice ASC, td.idturno_detalle ASC;";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(search))
                        {
                            cmd.Parameters.AddWithValue("@search", "%" + search.Trim() + "%");
                        }

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int dayIdx = Convert.ToInt32(reader["dia_indice"]);
                                int shiftId = Convert.ToInt32(reader["idturno"]);

                                list.Add(new ShiftDetail
                                {
                                    Id = Convert.ToInt32(reader["idturno_detalle"]),
                                    ShiftId = shiftId,
                                    ShiftName = "Turno #" + shiftId,
                                    DayIndex = dayIdx,
                                    DayName = ShiftDetail.GetDayName(dayIdx),
                                    ScheduleId = reader["idhorario"] != DBNull.Value ? Convert.ToInt32(reader["idhorario"]) : (int?)null,
                                    ScheduleName = reader["horario_nombre"] != DBNull.Value ? reader["horario_nombre"].ToString() : "Sin Horario",
                                    CheckInTime = reader["hora_in"] != DBNull.Value ? reader["hora_in"].ToString() : "00:00",
                                    CheckOutTime = reader["hora_out"] != DBNull.Value ? reader["hora_out"].ToString() : "00:00"
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in GetShiftDetails: " + ex.Message);
            }

            return list;
        }

        public bool InsertShiftDetail(ShiftDetail detail)
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    const string sql = @"
                        INSERT INTO turno_detalle (idturno_detalle, dia_indice, idturno, idhorario, hora_entrada, hora_salida)
                        VALUES ((SELECT COALESCE(MAX(idturno_detalle), 0) + 1 FROM turno_detalle), @dia, @turno, @horario, @in::time, @out::time);";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@dia", detail.DayIndex);
                        cmd.Parameters.AddWithValue("@turno", detail.ShiftId > 0 ? detail.ShiftId : 1);
                        cmd.Parameters.AddWithValue("@horario", (object)detail.ScheduleId ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@in", detail.CheckInTime);
                        cmd.Parameters.AddWithValue("@out", detail.CheckOutTime);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in InsertShiftDetail: " + ex.Message);
                return false;
            }
        }

        public bool UpdateShiftDetail(ShiftDetail detail)
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    const string sql = @"
                        UPDATE turno_detalle 
                        SET dia_indice = @dia,
                            idturno = @turno,
                            idhorario = @horario,
                            hora_entrada = @in::time,
                            hora_salida = @out::time
                        WHERE idturno_detalle = @id;";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", detail.Id);
                        cmd.Parameters.AddWithValue("@dia", detail.DayIndex);
                        cmd.Parameters.AddWithValue("@turno", detail.ShiftId > 0 ? detail.ShiftId : 1);
                        cmd.Parameters.AddWithValue("@horario", (object)detail.ScheduleId ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@in", detail.CheckInTime);
                        cmd.Parameters.AddWithValue("@out", detail.CheckOutTime);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in UpdateShiftDetail: " + ex.Message);
                return false;
            }
        }

        public bool DeleteShiftDetail(int id)
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    const string sql = "DELETE FROM turno_detalle WHERE idturno_detalle = @id;";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in DeleteShiftDetail: " + ex.Message);
                return false;
            }
        }

        #endregion
    }
}
