using System;
using System.Collections.Generic;
using System.Text;

namespace KooliProjekt.Application.Data.Repositories
{
    public class ReservationRepository : BaseRepository<Reservation>, IReservationRepository
    {
        public ReservationRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
