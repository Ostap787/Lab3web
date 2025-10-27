using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Lab1Web.Models
{
    public class Client
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ім'я обов'язкове")]
        [StringLength(100)]
        [Display(Name = "Ім'я")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Прізвище обов'язкове")]
        [StringLength(100)]
        [Display(Name = "Прізвище")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email обов'язковий")]
        [EmailAddress(ErrorMessage = "Невірний формат Email")]
        [Display(Name = "Електронна пошта")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Невірний формат телефону")]
        [Display(Name = "Телефон")]
        public string Phone { get; set; } = string.Empty;

        [Display(Name = "Адреса")]
        [StringLength(200)]
        public string Address { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Дата народження")]
        public DateTime? DateOfBirth { get; set; }

        public ICollection<Booking>? Bookings { get; set; } = new List<Booking>();
    }
}
