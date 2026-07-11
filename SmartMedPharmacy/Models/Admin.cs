using System;

namespace SmartMedPharmacy.Models
{
    public class Admin : Person
    {
        public Admin() { }

        public Admin(int id, string username, string password, string fullName)
            : base(id, username, password, fullName) { }

        public override string GetRole()
        {
            return "Admin";
        }
    }
}
