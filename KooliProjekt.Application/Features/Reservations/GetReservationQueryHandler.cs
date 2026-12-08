using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.ClientModel.Primitives;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Reservations
{
    public class GetReservationQueryHandler : IRequestHandler<GetReservationQuery, OperationResult<ReservationDto>>
    {
        private readonly IReservationRepository _reservationRepository;
        private readonly IUserProvider _userProvider;

        public GetReservationQueryHandler(IReservationRepository reservationRepository, IUserProvider userProvider)
        {
            _reservationRepository = reservationRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<ReservationDto>> Handle(GetReservationQuery request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            var response = new OperationResult<ReservationDto>();
            var value = await _reservationRepository.GetByIdAsync(request.Id);

            response.Value = new ReservationDto
            {
                Id = value.Id,
                StartTime = value.StartTime,
                EndTime = value.EndTime,
                StartKm = value.StartKm,
                EndKm = value.EndKm,
                TimePrice = value.TimePrice,
                KmPrice = value.KmPrice,
                IsCancelled = value.IsCancelled,
                CarId = value.CarId,
                UserId = value.UserId
            };

            return response;
        }
    }
}
