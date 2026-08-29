using System;
using System.Configuration;
using System.Data;
using Npgsql;

namespace RJCodeUI_M1.Data
{
    /// <summary>
    /// Administrador centralizado de conexiones para la base de datos PostgreSQL.
    /// </summary>
    public static class DbConnection
    {
        private static readonly string DefaultConnectionString =
            "Server=127.0.0.1;Port=5432;Database=bdsistemaasistencias;User Id=postgres;Password=callofduty1;";

        /// <summary>
        /// Obtiene la cadena de conexión configurada en App.config o la predeterminada.
        /// </summary>
        public static string ConnectionString
        {
            get
            {
                try
                {
                    var setting = ConfigurationManager.ConnectionStrings["PostgreSqlConnection"];
                    if (setting != null && !string.IsNullOrWhiteSpace(setting.ConnectionString))
                    {
                        return setting.ConnectionString;
                    }
                }
                catch
                {
                    // Fallback a la predeterminada si ocurre un error leyendo el config
                }

                return DefaultConnectionString;
            }
        }

        /// <summary>
        /// Crea y retorna una nueva instancia de NpgsqlConnection.
        /// </summary>
        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(ConnectionString);
        }

        /// <summary>
        /// Verifica la conectividad con el servidor PostgreSQL.
        /// </summary>
        public static bool TestConnection(out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }
    }
}
