using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Data
{
    public class MedicineRepository
    {
        public List<Medicine> GetAll()
        {
            DataTable table = DatabaseHelper.ExecuteQuery("SELECT * FROM Medicines ORDER BY Name");
            List<Medicine> list = new List<Medicine>();
            foreach (DataRow row in table.Rows) list.Add(MapRow(row));
            return list;
        }

        public Medicine GetById(int id)
        {
            DataTable table = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM Medicines WHERE MedicineId=@id", new MySqlParameter("@id", id));
            return table.Rows.Count == 0 ? null : MapRow(table.Rows[0]);
        }

        public int Add(Medicine m)
        {
            string sql = @"INSERT INTO Medicines
                (Name, Category, Dosage, Price, Stock, Supplier, ExpiryDate, DiscountPercent, RequiresPrescription)
                VALUES (@name, @cat, @dose, @price, @stock, @sup, @exp, @disc, @presc)";
            return DatabaseHelper.ExecuteInsertAndGetId(sql, BuildParameters(m));
        }

        public void Update(Medicine m)
        {
            string sql = @"UPDATE Medicines SET Name=@name, Category=@cat, Dosage=@dose, Price=@price,
                Stock=@stock, Supplier=@sup, ExpiryDate=@exp, DiscountPercent=@disc,
                RequiresPrescription=@presc WHERE MedicineId=@id";
            List<MySqlParameter> parameters = new List<MySqlParameter>(BuildParameters(m));
            parameters.Add(new MySqlParameter("@id", m.MedicineId));
            DatabaseHelper.ExecuteNonQuery(sql, parameters.ToArray());
        }

        public void Delete(int medicineId)
        {
            DatabaseHelper.ExecuteNonQuery("DELETE FROM Medicines WHERE MedicineId=@id",
                new MySqlParameter("@id", medicineId));
        }

        public void ReduceStock(int medicineId, int quantity)
        {
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE Medicines SET Stock = Stock - @q WHERE MedicineId=@id",
                new MySqlParameter("@q", quantity), new MySqlParameter("@id", medicineId));
        }

        // ---------------------------------------------------------------
        // Search algorithms
        // These operate in-memory over a list already fetched from the DB,
        // so the algorithms themselves (not SQL) satisfy the coursework's
        // "implement search algorithms" requirement.
        // ---------------------------------------------------------------

        /// <summary>
        /// Linear search: scans every medicine and keeps the ones whose
        /// name or category contains the given keyword (case-insensitive).
        /// Time complexity: O(n).
        /// </summary>
        public List<Medicine> LinearSearchByKeyword(List<Medicine> source, string keyword)
        {
            List<Medicine> results = new List<Medicine>();
            if (string.IsNullOrWhiteSpace(keyword))
                return source;

            string term = keyword.Trim().ToLower();
            foreach (Medicine m in source)
            {
                if (m.Name.ToLower().Contains(term) || m.Category.ToLower().Contains(term))
                    results.Add(m);
            }
            return results;
        }

        /// <summary>Filters medicines whose price falls within [min, max].</summary>
        public List<Medicine> FilterByPriceRange(List<Medicine> source, decimal min, decimal max)
        {
            List<Medicine> results = new List<Medicine>();
            foreach (Medicine m in source)
            {
                if (m.Price >= min && m.Price <= max)
                    results.Add(m);
            }
            return results;
        }

        /// <summary>
        /// Binary search: requires the list to already be sorted by name
        /// (ascending). Finds the first medicine with an exact name match.
        /// Time complexity: O(log n), used here as the "more efficient"
        /// optional search method for exact-name lookups.
        /// </summary>
        public Medicine BinarySearchByExactName(List<Medicine> sortedByName, string name)
        {
            int low = 0;
            int high = sortedByName.Count - 1;
            string target = name.Trim().ToLower();

            while (low <= high)
            {
                int mid = (low + high) / 2;
                string midName = sortedByName[mid].Name.ToLower();
                int comparison = string.Compare(midName, target, StringComparison.Ordinal);

                if (comparison == 0)
                    return sortedByName[mid];
                else if (comparison < 0)
                    low = mid + 1;
                else
                    high = mid - 1;
            }
            return null;
        }

        /// <summary>Simple ascending sort by name (insertion sort) used before a binary search.</summary>
        public List<Medicine> SortByName(List<Medicine> source)
        {
            List<Medicine> list = new List<Medicine>(source);
            for (int i = 1; i < list.Count; i++)
            {
                Medicine key = list[i];
                int j = i - 1;
                while (j >= 0 && string.Compare(list[j].Name, key.Name, StringComparison.OrdinalIgnoreCase) > 0)
                {
                    list[j + 1] = list[j];
                    j--;
                }
                list[j + 1] = key;
            }
            return list;
        }

        public List<Medicine> GetNearExpiryMedicines(List<Medicine> source)
        {
            List<Medicine> results = new List<Medicine>();
            foreach (Medicine m in source)
                if (m.IsNearExpiry) results.Add(m);
            return results;
        }

        private MySqlParameter[] BuildParameters(Medicine m)
        {
            return new MySqlParameter[]
            {
                new MySqlParameter("@name", m.Name),
                new MySqlParameter("@cat", m.Category),
                new MySqlParameter("@dose", (object)m.Dosage ?? DBNull.Value),
                new MySqlParameter("@price", m.Price),
                new MySqlParameter("@stock", m.Stock),
                new MySqlParameter("@sup", (object)m.Supplier ?? DBNull.Value),
                new MySqlParameter("@exp", (object)m.ExpiryDate ?? DBNull.Value),
                new MySqlParameter("@disc", m.DiscountPercent),
                new MySqlParameter("@presc", m.RequiresPrescription)
            };
        }

        private Medicine MapRow(DataRow row)
        {
            return new Medicine
            {
                MedicineId = (int)row["MedicineId"],
                Name = row["Name"].ToString(),
                Category = row["Category"].ToString(),
                Dosage = row["Dosage"] == DBNull.Value ? null : row["Dosage"].ToString(),
                Price = (decimal)row["Price"],
                Stock = (int)row["Stock"],
                Supplier = row["Supplier"] == DBNull.Value ? null : row["Supplier"].ToString(),
                ExpiryDate = row["ExpiryDate"] == DBNull.Value ? (DateTime?)null : (DateTime)row["ExpiryDate"],
                DiscountPercent = (decimal)row["DiscountPercent"],
                RequiresPrescription = row["RequiresPrescription"] != DBNull.Value && Convert.ToBoolean(row["RequiresPrescription"])
            };
        }
    }
}
