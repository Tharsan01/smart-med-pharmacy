using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Data
{
    public class CustomerRepository
    {
        public Customer ValidateLogin(string username, string password)
        {
            string sql = "SELECT * FROM Customers WHERE Username = @u AND Password = @p";
            DataTable table = DatabaseHelper.ExecuteQuery(sql,
                new MySqlParameter("@u", username),
                new MySqlParameter("@p", password));

            if (table.Rows.Count == 0) return null;
            return MapRow(table.Rows[0]);
        }

        public bool UsernameExists(string username)
        {
            object result = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Customers WHERE Username = @u",
                new MySqlParameter("@u", username));
            return (int)result > 0;
        }

        public int Register(Customer customer)
        {
            string sql = @"INSERT INTO Customers (Username, Password, FullName, Email, Phone, Address)
                           VALUES (@u, @p, @f, @e, @ph, @a)";
            return DatabaseHelper.ExecuteInsertAndGetId(sql,
                new MySqlParameter("@u", customer.Username),
                new MySqlParameter("@p", customer.Password),
                new MySqlParameter("@f", customer.FullName),
                new MySqlParameter("@e", (object)customer.Email ?? System.DBNull.Value),
                new MySqlParameter("@ph", (object)customer.Phone ?? System.DBNull.Value),
                new MySqlParameter("@a", (object)customer.Address ?? System.DBNull.Value));
        }

        public void UpdateProfile(Customer customer)
        {
            string sql = @"UPDATE Customers SET FullName=@f, Email=@e, Phone=@ph, Address=@a
                           WHERE CustomerId=@id";
            DatabaseHelper.ExecuteNonQuery(sql,
                new MySqlParameter("@f", customer.FullName),
                new MySqlParameter("@e", (object)customer.Email ?? System.DBNull.Value),
                new MySqlParameter("@ph", (object)customer.Phone ?? System.DBNull.Value),
                new MySqlParameter("@a", (object)customer.Address ?? System.DBNull.Value),
                new MySqlParameter("@id", customer.Id));
        }

        public List<Customer> GetAll()
        {
            DataTable table = DatabaseHelper.ExecuteQuery("SELECT * FROM Customers ORDER BY FullName");
            List<Customer> list = new List<Customer>();
            foreach (DataRow row in table.Rows) list.Add(MapRow(row));
            return list;
        }

        public void Delete(int customerId)
        {
            DatabaseHelper.ExecuteNonQuery("DELETE FROM Customers WHERE CustomerId=@id",
                new MySqlParameter("@id", customerId));
        }

        private Customer MapRow(DataRow row)
        {
            return new Customer(
                (int)row["CustomerId"],
                row["Username"].ToString(),
                row["Password"].ToString(),
                row["FullName"].ToString(),
                row["Email"] == System.DBNull.Value ? null : row["Email"].ToString(),
                row["Phone"] == System.DBNull.Value ? null : row["Phone"].ToString(),
                row["Address"] == System.DBNull.Value ? null : row["Address"].ToString());
        }
    }
}
