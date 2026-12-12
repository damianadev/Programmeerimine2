using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Reservations
{
    public class ListReservationQueryHandler : IRequestHandler<ListReservationQuery, OperationResult<PagedResult<ReservationDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListReservationQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<ReservationDto>>> Handle(ListReservationQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<ReservationDto>>();
            result.Value = PagedResult<ReservationDto>.Empty(request.PageSize);

            if ((request.Id.HasValue && request.Id.Value <= 0) ||
                (request.CarId.HasValue && request.CarId.Value <= 0) ||
                (request.UserId.HasValue && request.UserId.Value <= 0) ||
                (request.StartTimeFrom.HasValue && request.StartTimeTo.HasValue && request.StartTimeFrom > request.StartTimeTo) ||
                (request.EndTimeFrom.HasValue && request.EndTimeTo.HasValue && request.EndTimeFrom > request.EndTimeTo) ||
                (request.StartKmFrom.HasValue && request.StartKmTo.HasValue && request.StartKmFrom > request.StartKmTo) ||
                (request.EndKmFrom.HasValue && request.EndKmTo.HasValue && request.EndKmFrom > request.EndKmTo))
            {
                return result;
            }

            var query = _dbContext.Reservations.AsQueryable();

            if (request.Id.HasValue)
            {
                query = query.Where(reservation => reservation.Id == request.Id.Value);
            }

            if (request.CarId.HasValue)
            {
                query = query.Where(reservation => reservation.CarId == request.CarId.Value);
            }

            if (request.UserId.HasValue)
            {
                query = query.Where(reservation => reservation.UserId == request.UserId.Value);
            }

            if (request.IsCancelled.HasValue)
            {
                query = query.Where(reservation => reservation.IsCancelled == request.IsCancelled.Value);
            }

            if (request.StartTimeFrom.HasValue)
            {
                query = query.Where(reservation => reservation.StartTime >= request.StartTimeFrom.Value);
            }

            if (request.StartTimeTo.HasValue)
            {
                query = query.Where(reservation => reservation.StartTime <= request.StartTimeTo.Value);
            }

            if (request.EndTimeFrom.HasValue)
            {
                query = query.Where(reservation => reservation.EndTime >= request.EndTimeFrom.Value);
            }

            if (request.EndTimeTo.HasValue)
            {
                query = query.Where(reservation => reservation.EndTime <= request.EndTimeTo.Value);
            }

            if (request.StartKmFrom.HasValue)
            {
                query = query.Where(reservation => reservation.StartKm >= request.StartKmFrom.Value);
            }

            if (request.StartKmTo.HasValue)
            {
                query = query.Where(reservation => reservation.StartKm <= request.StartKmTo.Value);
            }

            if (request.EndKmFrom.HasValue)
            {
                query = query.Where(reservation => reservation.EndKm >= request.EndKmFrom.Value);
            }

            if (request.EndKmTo.HasValue)
            {
                query = query.Where(reservation => reservation.EndKm <= request.EndKmTo.Value);
            }

            result.Value = await query
                .AsNoTracking()
                .OrderByDescending(reservation => reservation.Id)
                .Select(reservation => new ReservationDto
                {
                    Id = reservation.Id,
                    StartTime = reservation.StartTime,
                    EndTime = reservation.EndTime,
                    StartKm = reservation.StartKm,
                    EndKm = reservation.EndKm,
                    TimePrice = reservation.TimePrice,
                    KmPrice = reservation.KmPrice,
                    IsCancelled = reservation.IsCancelled,
                    CarId = reservation.CarId,
                    UserId = reservation.UserId,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
