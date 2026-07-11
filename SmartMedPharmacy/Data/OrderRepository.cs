using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Data
{
    public class OrderRepository
    {
        private MedicineRepository medicineRepo = new MedicineRepository();

        /// <summary>Places a new order, reduces stock for each item, and saves order lines.</summary>
        public int PlaceOrder(Order order)
        {
            string orderSql = @"INSERT INTO Orders (CustomerId, OrderDate, Status, TotalAmount, PrescriptionFilePath)
                                 VALUES (@cust, @date, @status, @total, @presc)";

            int orderId = DatabaseHelper.ExecuteInsertAndGetId(orderSql,
                new MySqlParameter("@cust", order.CustomerId),
                new MySqlParameter("@date", DateTime.Now),
                new MySqlParameter("@status", Order.StatusPending),
                new MySqlParameter("@total", order.TotalAmount),
                new MySqlParameter("@presc", (object)order.PrescriptionFilePath ?? DBNull.Value));

            foreach (OrderItem item in order.Items)
            {
                string itemSql = @"INSERT INTO OrderItems (OrderId, MedicineId, MedicineName, Quantity, UnitPrice)
                                    VALUES (@oid, @mid, @name, @qty, @price)";
                DatabaseHelper.ExecuteNonQuery(itemSql,
                    new MySqlParameter("@oid", orderId),
                    new MySqlParameter("@mid", item.MedicineId),
                    new MySqlParameter("@name", item.MedicineName),
                    new MySqlParameter("@qty", item.Quantity),
                    new MySqlParameter("@price", item.UnitPrice));

                medicineRepo.ReduceStock(item.MedicineId, item.Quantity);
            }

            return orderId;
        }

        public List<Order> GetAllOrders()
        {
            string sql = @"SELECT o.*, c.FullName AS CustomerName FROM Orders o
                           INNER JOIN Customers c ON o.CustomerId = c.CustomerId
                           ORDER BY o.OrderDate DESC";
            DataTable table = DatabaseHelper.ExecuteQuery(sql);
            List<Order> orders = new List<Order>();
            foreach (DataRow row in table.Rows) orders.Add(MapOrderRow(row));
            if (orders.Count > 0)
            {
                LoadItemsForOrders(orders);
            }
            return orders;
        }

        public List<Order> GetOrdersByCustomer(int customerId)
        {
            string sql = @"SELECT o.*, c.FullName AS CustomerName FROM Orders o
                           INNER JOIN Customers c ON o.CustomerId = c.CustomerId
                           WHERE o.CustomerId=@id ORDER BY o.OrderDate DESC";
            DataTable table = DatabaseHelper.ExecuteQuery(sql, new MySqlParameter("@id", customerId));
            List<Order> orders = new List<Order>();
            foreach (DataRow row in table.Rows) orders.Add(MapOrderRow(row));
            if (orders.Count > 0)
            {
                LoadItemsForOrders(orders);
            }
            return orders;
        }

        public void UpdateStatus(int orderId, string newStatus)
        {
            DatabaseHelper.ExecuteNonQuery("UPDATE Orders SET Status=@s WHERE OrderId=@id",
                new MySqlParameter("@s", newStatus), new MySqlParameter("@id", orderId));
        }

        public decimal GetTotalSales()
        {
            object result = DatabaseHelper.ExecuteScalar(
                "SELECT COALESCE(SUM(TotalAmount),0) FROM Orders WHERE Status = 'Delivered'");
            return Convert.ToDecimal(result);
        }

        public int GetActiveOrderCount()
        {
            object result = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Orders WHERE Status <> 'Delivered'");
            return Convert.ToInt32(result);
        }

        private void LoadItemsForOrders(List<Order> orders)
        {
            foreach (Order order in orders)
            {
                DataTable items = DatabaseHelper.ExecuteQuery(
                    "SELECT * FROM OrderItems WHERE OrderId=@id",
                    new MySqlParameter("@id", order.OrderId));

                foreach (DataRow row in items.Rows)
                {
                    order.Items.Add(new OrderItem
                    {
                        OrderItemId = (int)row["OrderItemId"],
                        OrderId = (int)row["OrderId"],
                        MedicineId = (int)row["MedicineId"],
                        MedicineName = row["MedicineName"].ToString(),
                        Quantity = (int)row["Quantity"],
                        UnitPrice = (decimal)row["UnitPrice"]
                    });
                }
            }
        }

        private Order MapOrderRow(DataRow row)
        {
            return new Order
            {
                OrderId = (int)row["OrderId"],
                CustomerId = (int)row["CustomerId"],
                CustomerName = row["CustomerName"].ToString(),
                OrderDate = (DateTime)row["OrderDate"],
                Status = row["Status"].ToString(),
                TotalAmount = (decimal)row["TotalAmount"],
                PrescriptionFilePath = row["PrescriptionFilePath"] == DBNull.Value ? null : row["PrescriptionFilePath"].ToString()
            };
        }
    }
}
