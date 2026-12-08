using System;
using System.Collections.Generic;
using System.Text;

namespace KooliProjekt.Application.Data.Repositories
{
    public class CarRepository : BaseRepository<Car>, ICarRepository
    {
        public CarRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
