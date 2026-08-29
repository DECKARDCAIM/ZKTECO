using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Sockets;
using Npgsql;
using RJCodeUI_M1.Models;

namespace RJCodeUI_M1.Data
{
    /// <summary>
    /// Acceso a datos y operaciones para los dispositivos biométricos en PostgreSQL.
    /// </summary>
    public class BiometricData
    {
        /// <summary>
        /// Obtiene la lista de biométricos con filtros opcionales de búsqueda y estado.
        /// </summary>
        public List<BiometricDevice> GetBiometrics(string search = null, string statusFilter = null)
        {
            var list = new List<BiometricDevice>();

            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    string sql = @"
                        SELECT b.idbiometrico, b.numero_serie, b.nombre, b.direccion_ip, 
                               b.puerto, b.comm_key, b.ubicacion, b.modelo, 
                               b.estado_conexion, b.ultima_sincronizacion, b.activo,
                               (SELECT COUNT(*) FROM asistencia a WHERE a.idbiometrico = b.idbiometrico) AS total_marcaciones
                        FROM biometrico b
                        WHERE 1=1";

                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        sql += @" AND (LOWER(b.nombre) LIKE LOWER(@search) 
                                   OR LOWER(b.direccion_ip) LIKE LOWER(@search) 
                                   OR LOWER(b.numero_serie) LIKE LOWER(@search)
                                   OR LOWER(COALESCE(b.modelo, '')) LIKE LOWER(@search)
                                   OR LOWER(COALESCE(b.ubicacion, '')) LIKE LOWER(@search))";
                    }

                    if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "Todos")
                    {
                        if (statusFilter == "Activos")
                            sql += " AND b.activo = true";
                        else if (statusFilter == "Inactivos")
                            sql += " AND b.activo = false";
                        else if (statusFilter == "Conectados")
                            sql += " AND b.estado_conexion = 'Conectado'";
                        else if (statusFilter == "Desconectados")
                            sql += " AND b.estado_conexion = 'Desconectado'";
                    }

                    sql += " ORDER BY b.idbiometrico ASC;";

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
                                list.Add(new BiometricDevice
                                {
                                    Id = Convert.ToInt32(reader["idbiometrico"]),
                                    SerialNumber = reader["numero_serie"] != DBNull.Value ? reader["numero_serie"].ToString() : "",
                                    Name = reader["nombre"].ToString(),
                                    IpAddress = reader["direccion_ip"].ToString(),
                                    Port = Convert.ToInt32(reader["puerto"]),
                                    CommKey = Convert.ToInt32(reader["comm_key"]),
                                    Location = reader["ubicacion"] != DBNull.Value ? reader["ubicacion"].ToString() : "",
                                    Model = reader["modelo"] != DBNull.Value ? reader["modelo"].ToString() : "",
                                    ConnectionStatus = reader["estado_conexion"] != DBNull.Value ? reader["estado_conexion"].ToString() : "Desconectado",
                                    LastSync = reader["ultima_sincronizacion"] != DBNull.Value ? Convert.ToDateTime(reader["ultima_sincronizacion"]) : (DateTime?)null,
                                    IsActive = Convert.ToBoolean(reader["activo"]),
                                    TotalPunches = Convert.ToInt64(reader["total_marcaciones"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in GetBiometrics: " + ex.Message);
            }

            return list;
        }

        /// <summary>
        /// Inserta un nuevo dispositivo biométrico.
        /// </summary>
        public bool Insert(BiometricDevice device)
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    if (string.IsNullOrWhiteSpace(device.SerialNumber))
                    {
                        device.SerialNumber = "ZK-" + device.IpAddress.Replace(".", "") + "-" + DateTime.Now.ToString("HHmmss");
                    }

                    if (string.IsNullOrWhiteSpace(device.Model))
                    {
                        device.Model = "ZKTeco Terminal";
                    }

                    const string sql = @"
                        INSERT INTO biometrico (idbiometrico, numero_serie, nombre, direccion_ip, puerto, comm_key, ubicacion, modelo, estado_conexion, activo)
                        VALUES ((SELECT COALESCE(MAX(idbiometrico), 0) + 1 FROM biometrico), @sn, @name, @ip, @port, @commKey, @loc, @model, @status, @active);";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@sn", device.SerialNumber.Trim());
                        cmd.Parameters.AddWithValue("@name", device.Name.Trim());
                        cmd.Parameters.AddWithValue("@ip", device.IpAddress.Trim());
                        cmd.Parameters.AddWithValue("@port", device.Port > 0 ? device.Port : 4370);
                        cmd.Parameters.AddWithValue("@commKey", device.CommKey);
                        cmd.Parameters.AddWithValue("@loc", (object)device.Location ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@model", (object)device.Model ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@status", device.ConnectionStatus ?? "Desconectado");
                        cmd.Parameters.AddWithValue("@active", device.IsActive);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in Insert: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Actualiza los datos de un dispositivo biométrico.
        /// </summary>
        public bool Update(BiometricDevice device)
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    const string sql = @"
                        UPDATE biometrico 
                        SET nombre = @name,
                            direccion_ip = @ip,
                            puerto = @port,
                            ubicacion = @loc
                        WHERE idbiometrico = @id;";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", device.Id);
                        cmd.Parameters.AddWithValue("@name", device.Name.Trim());
                        cmd.Parameters.AddWithValue("@ip", device.IpAddress.Trim());
                        cmd.Parameters.AddWithValue("@port", device.Port > 0 ? device.Port : 4370);
                        cmd.Parameters.AddWithValue("@loc", (object)device.Location ?? DBNull.Value);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in Update: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Activa o desactiva un dispositivo biométrico.
        /// </summary>
        public bool SetActive(int id, bool active)
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string sql = active
                        ? "UPDATE biometrico SET activo = true WHERE idbiometrico = @id;"
                        : "UPDATE biometrico SET activo = false, estado_conexion = 'Desconectado' WHERE idbiometrico = @id;";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in SetActive: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Comprueba la conectividad TCP con el dispositivo biométrico y actualiza su estado.
        /// </summary>
        public bool TestConnection(int id, string ip, int port)
        {
            bool isConnected = false;

            try
            {
                using (var client = new TcpClient())
                {
                    var result = client.BeginConnect(ip, port, null, null);
                    bool success = result.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(2));

                    if (success && client.Connected)
                    {
                        client.EndConnect(result);
                        isConnected = true;
                    }
                }
            }
            catch
            {
                isConnected = false;
            }

            // Actualizar estado en base de datos
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string status = isConnected ? "Conectado" : "Desconectado";
                    string sql = isConnected
                        ? "UPDATE biometrico SET estado_conexion = @status, ultima_sincronizacion = NOW() WHERE idbiometrico = @id;"
                        : "UPDATE biometrico SET estado_conexion = @status WHERE idbiometrico = @id;";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@status", status);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                // Ignorar error de actualización de estado
            }

            return isConnected;
        }
    }
}
