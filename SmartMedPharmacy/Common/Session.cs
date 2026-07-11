using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Common
{
    /// <summary>Holds the currently logged-in user for the duration of the app session.</summary>
    public static class Session
    {
        public static Admin CurrentAdmin { get; set; }
        public static Customer CurrentCustomer { get; set; }

        public static void Clear()
        {
            CurrentAdmin = null;
            CurrentCustomer = null;
        }
    }
}
