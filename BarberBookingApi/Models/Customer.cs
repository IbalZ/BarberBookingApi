using System;
using System.ComponentModel.DataAnnotations;

namespace BarberBookingAPI.Models
{
    public class Customer
    {
        [Key]
        public int customer_id { get; set; }

        [Required]
        [MaxLength(100)]
        public string name { get; set; }

        [Required]
        [MaxLength(20)]
        public string phone { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string email { get; set; }
    }
}