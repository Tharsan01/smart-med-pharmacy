using System;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;

namespace SmartMedPharmacy.Data
{
    /// <summary>
    /// Central helper for opening connections and running commands against
    /// SmartMedPharmacyDB. All repository classes use this helper so that
    /// connection-handling code is written once only.
    /// </summary>
    public static class DatabaseHelper
    {
        private static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["SmartMedPharmacyDB"].ConnectionString; }
        }

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }

        /// <summary>Runs a SELECT and returns the result as a DataTable.</summary>
        public static DataTable ExecuteQuery(string sql, params MySqlParameter[] parameters)
        {
            using (MySqlConnection conn = GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        /// <summary>Runs an INSERT/UPDATE/DELETE and returns rows affected.</summary>
        public static int ExecuteNonQuery(string sql, params MySqlParameter[] parameters)
        {
            using (MySqlConnection conn = GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Runs an INSERT and returns the newly generated identity value.</summary>
        public static int ExecuteInsertAndGetId(string sql, params MySqlParameter[] parameters)
        {
            using (MySqlConnection conn = GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(sql + "; SELECT LAST_INSERT_ID();", conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                conn.Open();
                object result = cmd.ExecuteScalar();
                return Convert.ToInt32(result);
            }
        }

        /// <summary>Runs a SELECT that returns a single scalar value.</summary>
        public static object ExecuteScalar(string sql, params MySqlParameter[] parameters)
        {
            using (MySqlConnection conn = GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        /// <summary>Quick check used at startup to confirm the DB is reachable.</summary>
        public static bool TestConnection(out string errorMessage)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                }
                errorMessage = null;
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }
    }
}
