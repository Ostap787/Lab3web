using System;
using System.Collections.Generic;

namespace Lab1Web.Models
{
    public class Client
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        // 🔹 Властивість, якої не вистачало
        public DateTime DateOfBirth { get; set; }

        // 🔹 Навігаційна властивість (зв’язок із бронюваннями)
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
