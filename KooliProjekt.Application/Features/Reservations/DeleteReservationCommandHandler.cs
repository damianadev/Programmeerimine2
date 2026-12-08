using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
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
    public class DeleteReservationCommandHandler : IRequestHandler<DeleteReservationCommand, OperationResult>
    {
        private readonly IReservationRepository _reservationRepository;
        private readonly IUserProvider _userProvider;

        public DeleteReservationCommandHandler(IReservationRepository reservationRepository, IUserProvider userProvider)
        {
            _reservationRepository = reservationRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(DeleteReservationCommand request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            await _reservationRepository.DeleteAsync(request.Id);

            return new OperationResult();
        }
    }
}
