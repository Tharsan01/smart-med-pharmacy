using System.Data;
using MySql.Data.MySqlClient;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Data
{
    public class AdminRepository
    {
        public Admin ValidateLogin(string username, string password)
        {
            string sql = "SELECT AdminId, Username, Password, FullName FROM Admins WHERE Username = @u AND Password = @p";
            DataTable table = DatabaseHelper.ExecuteQuery(sql,
                new MySqlParameter("@u", username),
                new MySqlParameter("@p", password));

            if (table.Rows.Count == 0) return null;

            DataRow row = table.Rows[0];
            return new Admin(
                (int)row["AdminId"],
                row["Username"].ToString(),
                row["Password"].ToString(),
                row["FullName"].ToString());
        }
    }
}
