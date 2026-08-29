using System;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Npgsql;
using RJCodeUI_M1.Models;

namespace RJCodeUI_M1.Data
{
    /// <summary>
    /// Acceso a datos para usuarios y autenticación contra PostgreSQL.
    /// </summary>
    public class UserData
    {
        /// <summary>
        /// Realiza el login verificando el usuario/email y contraseña en la base de datos.
        /// </summary>
        public User Login(string usernameOrEmail, string password)
        {
            if (string.IsNullOrWhiteSpace(usernameOrEmail) || string.IsNullOrWhiteSpace(password))
                return null;

            const string query = @"
                SELECT u.idusuario, u.idrol, r.nombre AS rol_nombre, u.nombre, u.usuario, 
                       u.email, u.clave, u.clave_plana, u.tipo_documento, u.num_documento, 
                       u.direccion, u.telefono, u.estado, u.foto
                FROM usuario u
                INNER JOIN rol r ON u.idrol = r.idrol
                WHERE (LOWER(u.usuario) = LOWER(@input) OR LOWER(u.email) = LOWER(@input))
                  AND u.estado = TRUE
                LIMIT 1;";

            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@input", usernameOrEmail.Trim());

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string dbClave = reader["clave"] != DBNull.Value ? reader["clave"].ToString() : "";
                            string dbClavePlana = reader["clave_plana"] != DBNull.Value ? reader["clave_plana"].ToString() : "";

                            bool isPasswordValid = VerifyPassword(password, dbClave, dbClavePlana);

                            if (isPasswordValid)
                            {
                                int userId = Convert.ToInt32(reader["idusuario"]);
                                string fullName = reader["nombre"] != DBNull.Value ? reader["nombre"].ToString() : "";
                                string username = reader["usuario"] != DBNull.Value ? reader["usuario"].ToString() : "";
                                string email = reader["email"] != DBNull.Value ? reader["email"].ToString() : "";
                                string phone = reader["telefono"] != DBNull.Value ? reader["telefono"].ToString() : "";
                                string docType = reader["tipo_documento"] != DBNull.Value ? reader["tipo_documento"].ToString() : "";
                                string docNum = reader["num_documento"] != DBNull.Value ? reader["num_documento"].ToString() : "";
                                int roleId = Convert.ToInt32(reader["idrol"]);
                                string roleName = reader["rol_nombre"] != DBNull.Value ? reader["rol_nombre"].ToString() : "";

                                Image userPhoto = Properties.Resources.userProfile;
                                if (reader["foto"] != DBNull.Value)
                                {
                                    try
                                    {
                                        byte[] photoBytes = (byte[])reader["foto"];
                                        using (var ms = new MemoryStream(photoBytes))
                                        {
                                            userPhoto = Image.FromStream(ms);
                                        }
                                    }
                                    catch
                                    {
                                        userPhoto = Properties.Resources.userProfile;
                                    }
                                }

                                reader.Close();

                                // Actualizar último acceso
                                UpdateLastLogin(conn, userId);

                                // Dividir nombre en FirstName y LastName para compatibilidad con UI
                                string firstName = fullName;
                                string lastName = "";
                                int spaceIdx = fullName.IndexOf(' ');
                                if (spaceIdx > 0)
                                {
                                    firstName = fullName.Substring(0, spaceIdx);
                                    lastName = fullName.Substring(spaceIdx + 1);
                                }

                                return new User
                                {
                                    Id = userId,
                                    Username = username,
                                    Password = password,
                                    FirstName = firstName,
                                    LastName = lastName,
                                    FullName = fullName,
                                    Email = email,
                                    PhoneNumber = phone,
                                    DocumentType = docType,
                                    DocumentNumber = docNum,
                                    RoleId = roleId,
                                    RoleName = roleName,
                                    Birthdate = DateTime.Now,
                                    ProfilePicture = userPhoto
                                };
                            }
                        }
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Actualiza la información del perfil del usuario, incluyendo fotografía y contraseña opcional.
        /// </summary>
        public bool UpdateProfile(User user, string currentPassword = null, string newPassword = null)
        {
            if (user == null || user.Id <= 0) return false;

            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    // Si desea cambiar la contraseña, validar la actual primero
                    if (!string.IsNullOrEmpty(newPassword))
                    {
                        const string checkSql = "SELECT clave, clave_plana FROM usuario WHERE idusuario = @id;";
                        using (var checkCmd = new NpgsqlCommand(checkSql, conn))
                        {
                            checkCmd.Parameters.AddWithValue("@id", user.Id);
                            using (var reader = checkCmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    string dbClave = reader["clave"] != DBNull.Value ? reader["clave"].ToString() : "";
                                    string dbClavePlana = reader["clave_plana"] != DBNull.Value ? reader["clave_plana"].ToString() : "";

                                    if (!VerifyPassword(currentPassword, dbClave, dbClavePlana))
                                    {
                                        throw new Exception("La contraseña actual ingresada es incorrecta.");
                                    }
                                }
                            }
                        }
                    }

                    // Convertir imagen de perfil a byte[]
                    byte[] photoBytes = null;
                    if (user.ProfilePicture != null)
                    {
                        try
                        {
                            using (var ms = new MemoryStream())
                            {
                                using (var bmp = new Bitmap(user.ProfilePicture))
                                {
                                    bmp.Save(ms, ImageFormat.Png);
                                }
                                photoBytes = ms.ToArray();
                            }
                        }
                        catch
                        {
                            // Ignorar error de conversión de imagen
                        }
                    }

                    string fullName = (user.FirstName + " " + user.LastName).Trim();
                    if (string.IsNullOrEmpty(fullName)) fullName = user.FullName ?? user.Username;

                    string sql = @"
                        UPDATE usuario
                        SET nombre = @nombre,
                            usuario = @usuario,
                            email = @email,
                            telefono = @telefono,
                            foto = @foto";

                    if (!string.IsNullOrEmpty(newPassword))
                    {
                        sql += ", clave = @clave, clave_plana = @clave_plana";
                    }

                    sql += " WHERE idusuario = @id;";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", user.Id);
                        cmd.Parameters.AddWithValue("@nombre", fullName);
                        cmd.Parameters.AddWithValue("@usuario", user.Username.Trim());
                        cmd.Parameters.AddWithValue("@email", user.Email.Trim());
                        cmd.Parameters.AddWithValue("@telefono", (object)user.PhoneNumber ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@foto", (object)photoBytes ?? DBNull.Value);

                        if (!string.IsNullOrEmpty(newPassword))
                        {
                            cmd.Parameters.AddWithValue("@clave", newPassword);
                            cmd.Parameters.AddWithValue("@clave_plana", newPassword);
                        }

                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            user.FullName = fullName;
                            if (!string.IsNullOrEmpty(newPassword))
                            {
                                user.Password = newPassword;
                            }
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in UpdateProfile: " + ex.Message);
                throw;
            }

            return false;
        }

        private static void UpdateLastLogin(NpgsqlConnection conn, int userId)
        {
            try
            {
                using (var updateCmd = new NpgsqlCommand("UPDATE usuario SET ultimo_acceso = NOW() WHERE idusuario = @id;", conn))
                {
                    updateCmd.Parameters.AddWithValue("@id", userId);
                    updateCmd.ExecuteNonQuery();
                }
            }
            catch
            {
                // Ignorar error al registrar último acceso
            }
        }

        /// <summary>
        /// Restablece la contraseña de un usuario generando una clave temporal segura.
        /// </summary>
        public bool ResetPassword(string usernameOrEmail, out string generatedTempPass, out string matchedUsername, out string userFullName)
        {
            generatedTempPass = null;
            matchedUsername = null;
            userFullName = null;

            if (string.IsNullOrWhiteSpace(usernameOrEmail))
                return false;

            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    int userId = 0;
                    const string findSql = @"
                        SELECT idusuario, nombre, usuario, email 
                        FROM usuario 
                        WHERE (LOWER(usuario) = LOWER(@input) OR LOWER(email) = LOWER(@input))
                          AND estado = TRUE 
                        LIMIT 1;";

                    using (var cmd = new NpgsqlCommand(findSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@input", usernameOrEmail.Trim());

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                userId = Convert.ToInt32(reader["idusuario"]);
                                userFullName = reader["nombre"] != DBNull.Value ? reader["nombre"].ToString() : "";
                                matchedUsername = reader["usuario"] != DBNull.Value ? reader["usuario"].ToString() : "";
                            }
                        }
                    }

                    if (userId > 0)
                    {
                        var random = new Random();
                        int randomNum = random.Next(100000, 999999);
                        string tempPass = $"Temp{randomNum}";
                        generatedTempPass = tempPass;

                        string hashed = HashPassword(tempPass);

                        const string updateSql = @"
                            UPDATE usuario 
                            SET clave = @clave, clave_plana = @plain 
                            WHERE idusuario = @id;";

                        using (var updateCmd = new NpgsqlCommand(updateSql, conn))
                        {
                            updateCmd.Parameters.AddWithValue("@clave", hashed);
                            updateCmd.Parameters.AddWithValue("@plain", tempPass);
                            updateCmd.Parameters.AddWithValue("@id", userId);
                            updateCmd.ExecuteNonQuery();
                        }

                        // Registrar en log de auditoría
                        try
                        {
                            const string logSql = @"
                                INSERT INTO log_evento (severidad, modulo, accion, descripcion, usuario)
                                VALUES ('INFO', 'Autenticación', 'Recuperación de Contraseña', @desc, @user);";
                            using (var logCmd = new NpgsqlCommand(logSql, conn))
                            {
                                logCmd.Parameters.AddWithValue("@desc", $"Contraseña temporal generada para el usuario {matchedUsername}");
                                logCmd.Parameters.AddWithValue("@user", matchedUsername);
                                logCmd.ExecuteNonQuery();
                            }
                        }
                        catch { }

                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in ResetPassword: " + ex.Message);
            }

            return false;
        }

        /// <summary>
        /// Genera un hash PBKDF2 compatible con Django para almacenar contraseñas de forma segura.
        /// </summary>
        public static string HashPassword(string plainPassword)
        {
            if (string.IsNullOrEmpty(plainPassword)) plainPassword = "password";
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            string saltStr = Convert.ToBase64String(salt).Replace("+", "").Replace("/", "").Substring(0, 12);
            byte[] saltBytes = Encoding.UTF8.GetBytes(saltStr);
            byte[] passBytes = Encoding.UTF8.GetBytes(plainPassword);
            byte[] hashBytes = Pbkdf2Sha256(passBytes, saltBytes, 180000, 32);
            string hashB64 = Convert.ToBase64String(hashBytes);
            return $"pbkdf2_sha256$180000${saltStr}${hashB64}";
        }

        /// <summary>
        /// Valida la contraseña comparando texto plano o hash PBKDF2 de Django/BioTime.
        /// </summary>
        private static bool VerifyPassword(string inputPassword, string dbHash, string dbPlain)
        {
            if (string.IsNullOrEmpty(inputPassword)) return false;

            // 1. Comparar con clave plana si existe
            if (!string.IsNullOrEmpty(dbPlain) && dbPlain == inputPassword)
                return true;

            // 2. Comparar directamente con el campo clave si es plano
            if (!string.IsNullOrEmpty(dbHash) && dbHash == inputPassword)
                return true;

            // 3. Verificar hash PBKDF2 SHA256 (formato: pbkdf2_sha256$iterations$salt$hash)
            if (!string.IsNullOrEmpty(dbHash) && dbHash.StartsWith("pbkdf2_sha256$"))
            {
                try
                {
                    string[] parts = dbHash.Split('$');
                    if (parts.Length == 4)
                    {
                        int iterations = int.Parse(parts[1]);
                        string salt = parts[2];
                        string expectedHash = parts[3];

                        byte[] saltBytes = Encoding.UTF8.GetBytes(salt);
                        byte[] passwordBytes = Encoding.UTF8.GetBytes(inputPassword);

                        byte[] computedHashBytes = Pbkdf2Sha256(passwordBytes, saltBytes, iterations, 32);
                        string computedBase64 = Convert.ToBase64String(computedHashBytes);

                        return computedBase64 == expectedHash;
                    }
                }
                catch
                {
                    return false;
                }
            }

            return false;
        }

        /// <summary>
        /// Genera hash PBKDF2 con HMAC-SHA256 para compatibilidad con hashes de Django.
        /// </summary>
        private static byte[] Pbkdf2Sha256(byte[] password, byte[] salt, int iterations, int outputBytes)
        {
            using (var hmac = new HMACSHA256(password))
            {
                int hashLength = hmac.HashSize / 8;
                int totalBlocks = (outputBytes + hashLength - 1) / hashLength;
                byte[] result = new byte[outputBytes];
                int bytesWritten = 0;

                for (int block = 1; block <= totalBlocks; block++)
                {
                    byte[] saltBlock = new byte[salt.Length + 4];
                    Buffer.BlockCopy(salt, 0, saltBlock, 0, salt.Length);
                    saltBlock[salt.Length] = (byte)(block >> 24);
                    saltBlock[salt.Length + 1] = (byte)(block >> 16);
                    saltBlock[salt.Length + 2] = (byte)(block >> 8);
                    saltBlock[salt.Length + 3] = (byte)block;

                    byte[] u = hmac.ComputeHash(saltBlock);
                    byte[] f = (byte[])u.Clone();

                    for (int iter = 1; iter < iterations; iter++)
                    {
                        u = hmac.ComputeHash(u);
                        for (int j = 0; j < f.Length; j++)
                        {
                            f[j] ^= u[j];
                        }
                    }

                    int bytesToCopy = Math.Min(hashLength, outputBytes - bytesWritten);
                    Buffer.BlockCopy(f, 0, result, bytesWritten, bytesToCopy);
                    bytesWritten += bytesToCopy;
                }

                return result;
            }
        }
    }
}
