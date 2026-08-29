using System;
using System.Collections.Generic;
using System.Data;
using Npgsql;
using RJCodeUI_M1.Models;

namespace RJCodeUI_M1.Data
{
    /// <summary>
    /// Acceso a datos y operaciones para los empleados en PostgreSQL.
    /// </summary>
    public class EmployeeData
    {
        /// <summary>
        /// Obtiene la lista de empleados con filtros opcionales de búsqueda y estado.
        /// </summary>
        public List<Employee> GetEmployees(string search = null, string statusFilter = null)
        {
            var list = new List<Employee>();

            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                        SELECT e.idempleado, 
                               e.codigo_biometrico, 
                               e.nombre, 
                               e.apellido, 
                               COALESCE(NULLIF(e.nombre_completo, ''), TRIM(CONCAT(e.nombre, ' ', e.apellido))) AS nombre_completo,
                               e.num_documento, 
                               e.email, 
                               e.telefono, 
                               COALESCE(d.nombre, e.departamento, 'General') AS depto,
                               COALESCE(c.nombre, e.cargo, 'Personal') AS puesto,
                               e.genero,
                               e.fecha_nacimiento,
                               e.fecha_contratacion,
                               e.habilitado,
                               (SELECT COUNT(*) FROM asistencia a WHERE a.idempleado = e.idempleado) AS total_marcaciones
                        FROM empleado e
                        LEFT JOIN departamento d ON e.iddepartamento = d.iddepartamento
                        LEFT JOIN cargo c ON e.idcargo = c.idcargo
                        WHERE 1=1";

                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        sql += @" AND (LOWER(e.nombre) LIKE LOWER(@search) 
                                   OR LOWER(COALESCE(e.apellido, '')) LIKE LOWER(@search) 
                                   OR LOWER(COALESCE(e.nombre_completo, '')) LIKE LOWER(@search)
                                   OR LOWER(e.codigo_biometrico) LIKE LOWER(@search)
                                   OR LOWER(COALESCE(e.num_documento, '')) LIKE LOWER(@search)
                                   OR LOWER(COALESCE(d.nombre, e.departamento, '')) LIKE LOWER(@search)
                                   OR LOWER(COALESCE(c.nombre, e.cargo, '')) LIKE LOWER(@search))";
                    }

                    if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "Todos")
                    {
                        if (statusFilter == "Activos")
                            sql += " AND e.habilitado = true";
                        else if (statusFilter == "Inactivos")
                            sql += " AND e.habilitado = false";
                    }

                    sql += " ORDER BY e.idempleado ASC;";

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
                                list.Add(new Employee
                                {
                                    Id = Convert.ToInt32(reader["idempleado"]),
                                    BiometricCode = reader["codigo_biometrico"].ToString(),
                                    FirstName = reader["nombre"].ToString(),
                                    LastName = reader["apellido"] != DBNull.Value ? reader["apellido"].ToString() : "",
                                    FullName = reader["nombre_completo"] != DBNull.Value ? reader["nombre_completo"].ToString() : reader["nombre"].ToString(),
                                    DocumentNumber = reader["num_documento"] != DBNull.Value ? reader["num_documento"].ToString() : "",
                                    Email = reader["email"] != DBNull.Value ? reader["email"].ToString() : "",
                                    Phone = reader["telefono"] != DBNull.Value ? reader["telefono"].ToString() : "",
                                    Department = reader["depto"].ToString(),
                                    Position = reader["puesto"].ToString(),
                                    Gender = reader["genero"] != DBNull.Value ? reader["genero"].ToString() : "",
                                    Birthdate = reader["fecha_nacimiento"] != DBNull.Value ? Convert.ToDateTime(reader["fecha_nacimiento"]) : (DateTime?)null,
                                    HireDate = reader["fecha_contratacion"] != DBNull.Value ? Convert.ToDateTime(reader["fecha_contratacion"]) : (DateTime?)null,
                                    IsEnabled = Convert.ToBoolean(reader["habilitado"]),
                                    TotalPunches = Convert.ToInt64(reader["total_marcaciones"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in GetEmployees: " + ex.Message);
            }

            return list;
        }

        /// <summary>
        /// Activa o desactiva un empleado.
        /// </summary>
        public bool SetActive(int id, bool active)
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    const string sql = "UPDATE empleado SET habilitado = @active WHERE idempleado = @id;";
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
                System.Diagnostics.Debug.WriteLine("Error in SetActive Employee: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Registra un nuevo empleado.
        /// </summary>
        public bool Insert(Employee emp)
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    if (string.IsNullOrWhiteSpace(emp.BiometricCode))
                    {
                        // Obtener siguiente código biométrico numérico
                        using (var maxCmd = new NpgsqlCommand("SELECT COALESCE(MAX(idempleado), 0) + 1 FROM empleado;", conn))
                        {
                            emp.BiometricCode = maxCmd.ExecuteScalar().ToString();
                        }
                    }

                    string fullName = (emp.FirstName + " " + emp.LastName).Trim();

                    const string sql = @"
                        INSERT INTO empleado (idempleado, codigo_biometrico, nombre, apellido, nombre_completo, num_documento, email, telefono, departamento, cargo, habilitado)
                        VALUES ((SELECT COALESCE(MAX(idempleado), 0) + 1 FROM empleado), @code, @nombre, @apellido, @fullName, @doc, @email, @phone, @depto, @cargo, @habilitado);";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@code", emp.BiometricCode.Trim());
                        cmd.Parameters.AddWithValue("@nombre", emp.FirstName.Trim());
                        cmd.Parameters.AddWithValue("@apellido", (object)emp.LastName ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@fullName", fullName);
                        cmd.Parameters.AddWithValue("@doc", (object)emp.DocumentNumber ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@email", (object)emp.Email ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@phone", (object)emp.Phone ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@depto", (object)emp.Department ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@cargo", (object)emp.Position ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@habilitado", emp.IsEnabled);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in Insert Employee: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Actualiza los datos de un empleado.
        /// </summary>
        public bool Update(Employee emp)
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string fullName = (emp.FirstName + " " + emp.LastName).Trim();

                    const string sql = @"
                        UPDATE empleado 
                        SET codigo_biometrico = @code,
                            nombre = @nombre,
                            apellido = @apellido,
                            nombre_completo = @fullName,
                            num_documento = @doc,
                            email = @email,
                            telefono = @phone,
                            departamento = @depto,
                            cargo = @cargo
                        WHERE idempleado = @id;";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", emp.Id);
                        cmd.Parameters.AddWithValue("@code", emp.BiometricCode.Trim());
                        cmd.Parameters.AddWithValue("@nombre", emp.FirstName.Trim());
                        cmd.Parameters.AddWithValue("@apellido", (object)emp.LastName ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@fullName", fullName);
                        cmd.Parameters.AddWithValue("@doc", (object)emp.DocumentNumber ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@email", (object)emp.Email ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@phone", (object)emp.Phone ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@depto", (object)emp.Department ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@cargo", (object)emp.Position ?? DBNull.Value);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in Update Employee: " + ex.Message);
                return false;
            }
        }
    }
}
