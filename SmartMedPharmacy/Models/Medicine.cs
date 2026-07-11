using System;

namespace SmartMedPharmacy.Models
{
    public class Medicine
    {
        public int MedicineId { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string Dosage { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Supplier { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public decimal DiscountPercent { get; set; }
        public bool RequiresPrescription { get; set; }

        /// <summary>Price after the medicine's own discount is applied.</summary>
        public decimal DiscountedPrice
        {
            get { return Math.Round(Price - (Price * DiscountPercent / 100m), 2); }
        }

        /// <summary>True when the medicine expires within the next 30 days.</summary>
        public bool IsNearExpiry
        {
            get
            {
                if (ExpiryDate == null) return false;
                return (ExpiryDate.Value - DateTime.Now).TotalDays <= 30;
            }
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
