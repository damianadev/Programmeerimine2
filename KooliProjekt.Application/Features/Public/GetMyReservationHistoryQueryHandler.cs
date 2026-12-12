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

            var query = _context.Reservations
                .Where(x => x.UserId == userId)
                .AsQueryable();

            if (request.Id.HasValue)
            {
                query = query.Where(x => x.Id == request.Id.Value);
            }

            if (request.CarId.HasValue)
            {
                query = query.Where(x => x.CarId == request.CarId.Value);
            }

            if (request.IsCancelled.HasValue)
            {
                query = query.Where(x => x.IsCancelled == request.IsCancelled.Value);
            }

            if (request.StartTimeFrom.HasValue)
            {
                query = query.Where(x => x.StartTime >= request.StartTimeFrom.Value);
            }

            if (request.StartTimeTo.HasValue)
            {
                query = query.Where(x => x.StartTime <= request.StartTimeTo.Value);
            }

            if (request.EndTimeFrom.HasValue)
            {
                query = query.Where(x => x.EndTime >= request.EndTimeFrom.Value);
            }

            if (request.EndTimeTo.HasValue)
            {
                query = query.Where(x => x.EndTime <= request.EndTimeTo.Value);
            }

            if (request.StartKmFrom.HasValue)
            {
                query = query.Where(x => x.StartKm >= request.StartKmFrom.Value);
            }

            if (request.StartKmTo.HasValue)
            {
                query = query.Where(x => x.StartKm <= request.StartKmTo.Value);
            }

            if (request.EndKmFrom.HasValue)
            {
                query = query.Where(x => x.EndKm >= request.EndKmFrom.Value);
            }

            if (request.EndKmTo.HasValue)
            {
                query = query.Where(x => x.EndKm <= request.EndKmTo.Value);
            }

            if ((request.Id.HasValue && request.Id.Value <= 0) ||
                (request.CarId.HasValue && request.CarId.Value <= 0) ||
                (request.StartTimeFrom.HasValue && request.StartTimeTo.HasValue && request.StartTimeFrom > request.StartTimeTo) ||
                (request.EndTimeFrom.HasValue && request.EndTimeTo.HasValue && request.EndTimeFrom > request.EndTimeTo) ||
                (request.StartKmFrom.HasValue && request.StartKmTo.HasValue && request.StartKmFrom > request.StartKmTo) ||
                (request.EndKmFrom.HasValue && request.EndKmTo.HasValue && request.EndKmFrom > request.EndKmTo))
            {
                return new List<ReservationDto>();
            }

            return await query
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