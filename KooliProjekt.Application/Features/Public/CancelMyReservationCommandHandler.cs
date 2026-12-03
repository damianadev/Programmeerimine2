using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class CancelMyReservationCommandHandler : IRequestHandler<CancelMyReservationCommand, OperationResult>
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserProvider _userProvider;

        public CancelMyReservationCommandHandler(ApplicationDbContext context, IUserProvider userProvider)
        {
            _context = context;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(CancelMyReservationCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var userId = _userProvider.UserId();

            var reservation = await _context.Reservations
                .FirstOrDefaultAsync(
                    x => x.Id == request.Id && x.UserId == userId,
                    cancellationToken);

            if (reservation == null)
            {
                return result.AddError("Reservation not found");
            }

            if (reservation.IsCancelled)
            {
                return result.AddError("Reservation is already cancelled");
            }

            var car = await _context.Cars
                .FirstOrDefaultAsync(
                    x => x.Id == reservation.CarId,
                    cancellationToken);

            if (car != null)
            {
                car.IsReserved = false;
            }

            reservation.IsCancelled = true;

            await _context.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}
