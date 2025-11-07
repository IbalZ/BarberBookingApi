using BarberBookingAPI.Models;
using System;
using System.ComponentModel.DataAnnotations;

namespace BarberBookingAPI.Models
{
    public class Appointment
    {
        [Key]
        public int appointment_id { get; set; }
        public string customer_name { get; set; }
        public DateTime appointment_date { get; set; }
        public string service { get; set; }
    }
}