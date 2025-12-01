using System;
using System.ComponentModel.DataAnnotations;

namespace Lab1Web.Models
{
    public class ChatMessage
    {
        public int Id { get; set; }

        [Required]
        public string Sender { get; set; } = string.Empty;

        public string? Receiver { get; set; }

        [Required]
        public string Text { get; set; } = string.Empty; // <-- замість Message

        public DateTime SentAt { get; set; } = DateTime.Now;

        public string? FileUrl { get; set; } // <-- замість FilePath
    }
}
