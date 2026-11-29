using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class GetMyReservationsQueryHandler
        : IRequestHandler<GetMyReservationsQuery, List<ReservationDto>>
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserProvider _userProvider;

        public GetMyReservationsQueryHandler(
            ApplicationDbContext context,
            IUserProvider userProvider)
        {
            _context = context;
            _userProvider = userProvider;
        }

        public async Task<List<ReservationDto>> Handle(
            GetMyReservationsQuery request,
            CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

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
                    CarId = x.CarId,
                    UserId = x.UserId
                })
                .ToListAsync(cancellationToken);
        }
    }
}