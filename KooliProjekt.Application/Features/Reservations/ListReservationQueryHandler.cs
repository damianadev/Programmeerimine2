using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Features.Invoices;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Reservations
{
    public class ListReservationQueryHandler : IRequestHandler<ListReservationQuery, OperationResult<PagedResult<ReservationDto>>>
    {
        private readonly IReservationRepository _reservationRepository;
        private readonly IUserProvider _userProvider;

        public ListReservationQueryHandler(IReservationRepository reservationRepository, IUserProvider userProvider)
        {
            _reservationRepository = reservationRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<ReservationDto>>> Handle(ListReservationQuery request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            var result = new OperationResult<PagedResult<ReservationDto>>();
            var value = await _reservationRepository.ListAsync(request.Page, request.PageSize);
            var pagedResult = new PagedResult<ReservationDto>
            {
                CurrentPage = value.CurrentPage,
                PageSize = value.PageSize,
                PageCount = value.PageCount,
                RowCount = value.RowCount
            };

            pagedResult.Results = value.Results.Select(list => new ReservationDto
            {
                Id = list.Id,
                StartTime = list.StartTime,
                EndTime = list.EndTime,
                StartKm = list.StartKm,
                EndKm = list.EndKm,
                TimePrice = list.TimePrice,
                KmPrice = list.KmPrice,
                IsCancelled = list.IsCancelled,
                CarId = list.CarId,
                UserId = list.UserId
            }).ToList();

            result.Value = pagedResult;

            return result;
        }
    }
}
