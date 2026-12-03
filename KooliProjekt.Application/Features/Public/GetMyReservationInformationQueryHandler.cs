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
    public class GetReservationInformationQueryHandler : IRequestHandler<GetReservationInformationQuery, ReservationDto>
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserProvider _userProvider;

        public GetReservationInformationQueryHandler(ApplicationDbContext context, IUserProvider userProvider)
        {
            _context = context;
            _userProvider = userProvider;
        }

        public async Task<ReservationDto> Handle(
            GetReservationInformationQuery request,
            CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            return await _context.Reservations
                .Where(x => x.Id == request.Id && x.UserId == userId)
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
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}