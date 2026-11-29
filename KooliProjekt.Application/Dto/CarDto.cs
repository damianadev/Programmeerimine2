using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace KooliProjekt.Application.Dto
{
    public class CarDto
    {
        public int Id { get; set; }
        public bool IsReserved { get; set; }
        public int CarModelId { get; set; }
        public CarModelDto CarModel { get; set; }
    }
}
