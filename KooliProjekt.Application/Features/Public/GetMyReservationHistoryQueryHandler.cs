using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Public
{
    public class GetMyReservationHistoryQueryHandler
        : IRequestHandler<GetMyReservationHistoryQuery, List<ReservationDto>>
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserProvider _userProvider;

        public GetMyReservationHistoryQueryHandler(
            ApplicationDbContext context,
            IUserProvider userProvider)
        {
            _context = context;
            _userProvider = userProvider;
        }

        public async Task<List<ReservationDto>> Handle(
            GetMyReservationHistoryQuery request,
            CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            if (userId == null)
            {
                return new List<ReservationDto>();
            }

            return await _context.Reservations
                .Where(x => x.UserId == userId)
                .Select(x => new ReservationDto
                {
                    Id = x.Id,
                    StartTime = x.StartTime,
                    EndTime = x.EndTime,
                    StartKm = x.StartKm,
                    EndKm = x.EndKm,
                    TimePrice = x.TimePrice,
                    KmPrice = x.KmPrice,
                    IsCancelled = x.IsCancelled,
                    CarId = x.CarId,
                    UserId = x.UserId
                })
                .ToListAsync(cancellationToken);
        }
    }
}
