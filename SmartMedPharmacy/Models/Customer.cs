using System;

namespace SmartMedPharmacy.Models
{
    public class Customer : Person
    {
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }

        public Customer() { }

        public Customer(int id, string username, string password, string fullName,
                         string email, string phone, string address)
            : base(id, username, password, fullName)
        {
            Email = email;
            Phone = phone;
            Address = address;
        }

        public override string GetRole()
        {
            return "Customer";
        }
    }
}
