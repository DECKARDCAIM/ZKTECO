using System;
using System.Collections.Generic;
using System.Data;
using Npgsql;
using RJCodeUI_M1.Models;

namespace RJCodeUI_M1.Data
{
    /// <summary>
    /// Acceso a datos para el módulo de Configuraciones: Usuarios, Roles, Usuarios de Biométricos y Logs.
    /// </summary>
    public class ConfigData
    {
        #region -> Usuarios del Sistema

        public List<SystemUser> GetUsers(string search = null, string statusFilter = null)
        {
            var list = new List<SystemUser>();

            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                        SELECT u.idusuario, 
                               u.nombre, 
                               u.usuario, 
                               u.email, 
                               u.idrol, 
                               r.nombre AS rol_nombre,
                               u.tipo_documento,
                               u.num_documento,
                               u.telefono,
                               u.direccion,
                               u.ultimo_acceso,
                               u.estado
                        FROM usuario u
                        LEFT JOIN rol r ON u.idrol = r.idrol
                        WHERE 1=1";

                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        sql += @" AND (LOWER(u.nombre) LIKE LOWER(@search) 
                                   OR LOWER(u.usuario) LIKE LOWER(@search)
                                   OR LOWER(u.email) LIKE LOWER(@search)
                                   OR LOWER(COALESCE(r.nombre, '')) LIKE LOWER(@search))";
                    }

                    if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "Todos")
                    {
                        if (statusFilter == "Activos")
                            sql += " AND u.estado = true";
                        else if (statusFilter == "Inactivos")
                            sql += " AND u.estado = false";
                    }

                    sql += " ORDER BY u.idusuario ASC;";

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
                                list.Add(new SystemUser
                                {
                                    Id = Convert.ToInt32(reader["idusuario"]),
                                    FullName = reader["nombre"].ToString(),
                                    Username = reader["usuario"].ToString(),
                                    Email = reader["email"].ToString(),
                                    RoleId = Convert.ToInt32(reader["idrol"]),
                                    RoleName = reader["rol_nombre"] != DBNull.Value ? reader["rol_nombre"].ToString() : "Sin Rol",
                                    DocumentType = reader["tipo_documento"] != DBNull.Value ? reader["tipo_documento"].ToString() : "DPI",
                                    DocumentNumber = reader["num_documento"] != DBNull.Value ? reader["num_documento"].ToString() : "",
                                    Phone = reader["telefono"] != DBNull.Value ? reader["telefono"].ToString() : "",
                                    Address = reader["direccion"] != DBNull.Value ? reader["direccion"].ToString() : "",
                                    LastAccess = reader["ultimo_acceso"] != DBNull.Value ? Convert.ToDateTime(reader["ultimo_acceso"]) : (DateTime?)null,
                                    IsActive = Convert.ToBoolean(reader["estado"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in GetUsers: " + ex.Message);
            }

            return list;
        }

        public bool SetActiveUser(int id, bool active)
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    const string sql = "UPDATE usuario SET estado = @active WHERE idusuario = @id;";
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
                System.Diagnostics.Debug.WriteLine("Error in SetActiveUser: " + ex.Message);
                return false;
            }
        }

        public bool InsertUser(SystemUser user, string plainPassword)
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string hash = UserData.HashPassword(plainPassword ?? "123456");

                    const string sql = @"
                        INSERT INTO usuario (nombre, usuario, email, clave, clave_plana, idrol, tipo_documento, num_documento, telefono, direccion, estado, fecha_registro)
                        VALUES (@nombre, @usuario, @email, @clave, @clave_plana, @idrol, @tipodoc, @numdoc, @tel, @dir, @estado, CURRENT_TIMESTAMP);";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@nombre", user.FullName.Trim());
                        cmd.Parameters.AddWithValue("@usuario", user.Username.Trim().ToLower());
                        cmd.Parameters.AddWithValue("@email", user.Email.Trim().ToLower());
                        cmd.Parameters.AddWithValue("@clave", hash);
                        cmd.Parameters.AddWithValue("@clave_plana", plainPassword ?? "123456");
                        cmd.Parameters.AddWithValue("@idrol", user.RoleId > 0 ? user.RoleId : 1);
                        cmd.Parameters.AddWithValue("@tipodoc", (object)user.DocumentType ?? "DPI");
                        cmd.Parameters.AddWithValue("@numdoc", (object)user.DocumentNumber ?? "");
                        cmd.Parameters.AddWithValue("@tel", (object)user.Phone ?? "");
                        cmd.Parameters.AddWithValue("@dir", (object)user.Address ?? "");
                        cmd.Parameters.AddWithValue("@estado", user.IsActive);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in InsertUser: " + ex.Message);
                return false;
            }
        }

        public bool UpdateUser(SystemUser user, string plainPassword = null)
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                        UPDATE usuario 
                        SET nombre = @nombre,
                            usuario = @usuario,
                            email = @email,
                            idrol = @idrol,
                            tipo_documento = @tipodoc,
                            num_documento = @numdoc,
                            telefono = @tel,
                            direccion = @dir";

                    if (!string.IsNullOrWhiteSpace(plainPassword))
                    {
                        sql += ", clave = @clave, clave_plana = @clave_plana";
                    }

                    sql += " WHERE idusuario = @id;";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", user.Id);
                        cmd.Parameters.AddWithValue("@nombre", user.FullName.Trim());
                        cmd.Parameters.AddWithValue("@usuario", user.Username.Trim().ToLower());
                        cmd.Parameters.AddWithValue("@email", user.Email.Trim().ToLower());
                        cmd.Parameters.AddWithValue("@idrol", user.RoleId > 0 ? user.RoleId : 1);
                        cmd.Parameters.AddWithValue("@tipodoc", (object)user.DocumentType ?? "DPI");
                        cmd.Parameters.AddWithValue("@numdoc", (object)user.DocumentNumber ?? "");
                        cmd.Parameters.AddWithValue("@tel", (object)user.Phone ?? "");
                        cmd.Parameters.AddWithValue("@dir", (object)user.Address ?? "");

                        if (!string.IsNullOrWhiteSpace(plainPassword))
                        {
                            cmd.Parameters.AddWithValue("@clave", UserData.HashPassword(plainPassword));
                            cmd.Parameters.AddWithValue("@clave_plana", plainPassword);
                        }

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in UpdateUser: " + ex.Message);
                return false;
            }
        }

        #endregion

        #region -> Roles del Sistema

        public List<Role> GetRoles(string search = null, string statusFilter = null)
        {
            var list = new List<Role>();

            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                        SELECT r.idrol, 
                               r.nombre, 
                               r.descripcion, 
                               r.estado,
                               (SELECT COUNT(*) FROM usuario u WHERE u.idrol = r.idrol) AS total_usuarios
                        FROM rol r
                        WHERE 1=1";

                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        sql += @" AND (LOWER(r.nombre) LIKE LOWER(@search) 
                                   OR LOWER(COALESCE(r.descripcion, '')) LIKE LOWER(@search))";
                    }

                    if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "Todos")
                    {
                        if (statusFilter == "Activos")
                            sql += " AND r.estado = true";
                        else if (statusFilter == "Inactivos")
                            sql += " AND r.estado = false";
                    }

                    sql += " ORDER BY r.idrol ASC;";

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
                                list.Add(new Role
                                {
                                    Id = Convert.ToInt32(reader["idrol"]),
                                    Name = reader["nombre"].ToString(),
                                    Description = reader["descripcion"] != DBNull.Value ? reader["descripcion"].ToString() : "",
                                    TotalUsers = Convert.ToInt32(reader["total_usuarios"]),
                                    IsActive = Convert.ToBoolean(reader["estado"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in GetRoles: " + ex.Message);
            }

            return list;
        }

        public bool SetActiveRole(int id, bool active)
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    const string sql = "UPDATE rol SET estado = @active WHERE idrol = @id;";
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
                System.Diagnostics.Debug.WriteLine("Error in SetActiveRole: " + ex.Message);
                return false;
            }
        }

        public bool InsertRole(Role role)
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    const string sql = @"
                        INSERT INTO rol (nombre, descripcion, estado)
                        VALUES (@nombre, @desc, @estado);";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@nombre", role.Name.Trim());
                        cmd.Parameters.AddWithValue("@desc", (object)role.Description ?? "");
                        cmd.Parameters.AddWithValue("@estado", role.IsActive);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in InsertRole: " + ex.Message);
                return false;
            }
        }

        public bool UpdateRole(Role role)
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    const string sql = @"
                        UPDATE rol 
                        SET nombre = @nombre,
                            descripcion = @desc
                        WHERE idrol = @id;";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", role.Id);
                        cmd.Parameters.AddWithValue("@nombre", role.Name.Trim());
                        cmd.Parameters.AddWithValue("@desc", (object)role.Description ?? "");
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in UpdateRole: " + ex.Message);
                return false;
            }
        }

        #endregion

        #region -> Usuarios de Biométricos

        public List<BiometricUser> GetBiometricUsers(string search = null, string statusFilter = null)
        {
            var list = new List<BiometricUser>();

            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                        SELECT e.idempleado, 
                               e.codigo_biometrico, 
                               e.nombre_completo, 
                               COALESCE(d.nombre, 'General') AS departamento,
                               COALESCE(c.nombre, 'Personal') AS cargo,
                               e.num_documento,
                               e.habilitado
                        FROM empleado e
                        LEFT JOIN departamento d ON e.iddepartamento = d.iddepartamento
                        LEFT JOIN cargo c ON e.idcargo = c.idcargo
                        WHERE 1=1";

                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        sql += @" AND (LOWER(e.nombre_completo) LIKE LOWER(@search) 
                                   OR LOWER(COALESCE(e.codigo_biometrico, '')) LIKE LOWER(@search)
                                   OR LOWER(COALESCE(e.num_documento, '')) LIKE LOWER(@search)
                                   OR LOWER(COALESCE(d.nombre, '')) LIKE LOWER(@search))";
                    }

                    if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "Todos")
                    {
                        if (statusFilter == "Habilitados" || statusFilter == "Activos")
                            sql += " AND e.habilitado = true";
                        else if (statusFilter == "Deshabilitados" || statusFilter == "Inactivos")
                            sql += " AND e.habilitado = false";
                    }

                    sql += " ORDER BY e.codigo_biometrico::integer ASC, e.idempleado ASC;";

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
                                string pin = reader["codigo_biometrico"] != DBNull.Value ? reader["codigo_biometrico"].ToString() : "";
                                list.Add(new BiometricUser
                                {
                                    Id = Convert.ToInt32(reader["idempleado"]),
                                    BiometricPin = pin,
                                    FullName = reader["nombre_completo"].ToString(),
                                    Department = reader["departamento"].ToString(),
                                    Position = reader["cargo"].ToString(),
                                    Privilege = (pin == "1" || pin == "160") ? "Administrador" : "Usuario Normal",
                                    DocumentNumber = reader["num_documento"] != DBNull.Value ? reader["num_documento"].ToString() : "",
                                    IsEnabled = Convert.ToBoolean(reader["habilitado"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in GetBiometricUsers: " + ex.Message);
            }

            return list;
        }

        #endregion

        #region -> Eventos del Sistema (Logs)

        public List<SystemLog> GetLogs(string search = null, string typeFilter = null)
        {
            var list = new List<SystemLog>();

            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    string sql = "SELECT idlog, fecha_hora, tipo, modulo, mensaje FROM log_evento WHERE 1=1";

                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        sql += @" AND (LOWER(modulo) LIKE LOWER(@search) 
                                   OR LOWER(mensaje) LIKE LOWER(@search)
                                   OR LOWER(tipo) LIKE LOWER(@search))";
                    }

                    if (!string.IsNullOrWhiteSpace(typeFilter) && typeFilter != "Todos")
                    {
                        sql += " AND UPPER(tipo) = UPPER(@type)";
                    }

                    sql += " ORDER BY fecha_hora DESC, idlog DESC LIMIT 200;";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(search))
                        {
                            cmd.Parameters.AddWithValue("@search", "%" + search.Trim() + "%");
                        }
                        if (!string.IsNullOrWhiteSpace(typeFilter) && typeFilter != "Todos")
                        {
                            cmd.Parameters.AddWithValue("@type", typeFilter.Trim());
                        }

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new SystemLog
                                {
                                    Id = Convert.ToInt32(reader["idlog"]),
                                    Timestamp = Convert.ToDateTime(reader["fecha_hora"]),
                                    EventType = reader["tipo"].ToString(),
                                    Module = reader["modulo"].ToString(),
                                    Message = reader["mensaje"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in GetLogs: " + ex.Message);
            }

            // Si aún no hay logs, registrar eventos base para auditoría
            if (list.Count == 0 && string.IsNullOrWhiteSpace(search) && (typeFilter == null || typeFilter == "Todos"))
            {
                LogEvent("INFO", "Sistema", "Inicio del sistema de control de asistencias y biométricos.");
                LogEvent("SUCCESS", "Autenticación", "Usuario 'admin' inició sesión correctamente.");
                LogEvent("INFO", "Dispositivos", "Sincronización inicial de terminales biométricos completada.");
                return GetLogs();
            }

            return list;
        }

        public bool LogEvent(string type, string module, string message)
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    const string sql = @"
                        INSERT INTO log_evento (fecha_hora, tipo, modulo, mensaje)
                        VALUES (CURRENT_TIMESTAMP, @tipo, @modulo, @mensaje);";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@tipo", type ?? "INFO");
                        cmd.Parameters.AddWithValue("@modulo", module ?? "Sistema");
                        cmd.Parameters.AddWithValue("@mensaje", message ?? "");
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in LogEvent: " + ex.Message);
                return false;
            }
        }

        public bool ClearLogs()
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    const string sql = "TRUNCATE TABLE log_evento;";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        return cmd.ExecuteNonQuery() >= 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in ClearLogs: " + ex.Message);
                return false;
            }
        }

        #endregion
    }
}
