using System;
using System.Collections.Generic;

namespace Lab1Web.Models
{
    public class Tour
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public int DurationDays { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public decimal Price { get; set; }

        public string Description { get; set; } = string.Empty;

        // 🔹 Додаємо поле, якого не вистачало
        public int AvailableSeats { get; set; }

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
