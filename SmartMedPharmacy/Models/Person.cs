using System;

namespace SmartMedPharmacy.Models
{
    /// <summary>
    /// Base class for any person who can log in to the system.
    /// Demonstrates inheritance: Admin and Customer both derive from Person.
    /// </summary>
    public abstract class Person
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }

        protected Person() { }

        protected Person(int id, string username, string password, string fullName)
        {
            Id = id;
            Username = username;
            Password = password;
            FullName = fullName;
        }

        /// <summary>Every type of person must describe their own role.</summary>
        public abstract string GetRole();
    }
}
