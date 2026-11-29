using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data
{
    public class Car
    {
        public int Id { get; set; }

        [Required]
        public bool IsReserved { get; set; }

        public int CarModelId { get; set; }
        
        [Required]
        public CarModel CarModel { get; set; }
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
