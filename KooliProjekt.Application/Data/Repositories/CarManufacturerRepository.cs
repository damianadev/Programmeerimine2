using System;
using System.Collections.Generic;
using System.Text;

namespace KooliProjekt.Application.Data.Repositories
{
    public class CarManufacturerRepository : BaseRepository<CarManufacturer>, ICarManufacturerRepository
    {
        public CarManufacturerRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
