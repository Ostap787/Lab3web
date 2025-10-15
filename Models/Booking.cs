using System;
using System.ComponentModel.DataAnnotations;

namespace Lab1Web.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [Required]
        public int ClientId { get; set; }
        public Client Client { get; set; }

        [Required]
        public int TourId { get; set; }
        public Tour Tour { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime BookingDate { get; set; }

        [Range(1, 100)]
        public int Seats { get; set; }

        [Required]
        public string Status { get; set; }
    }
}
