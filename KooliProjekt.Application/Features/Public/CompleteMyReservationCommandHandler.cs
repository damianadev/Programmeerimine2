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
    public class CompleteMyReservationCommandHandler
        : IRequestHandler<CompleteMyReservationCommand, OperationResult>
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserProvider _userProvider;

        public CompleteMyReservationCommandHandler(
            ApplicationDbContext context,
            IUserProvider userProvider)
        {
            _context = context;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(
            CompleteMyReservationCommand request,
            CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var userId = _userProvider.UserId();

            if (userId == null)
            {
                return result.AddError("User not found");
            }

            var reservation = await _context.Reservations
                .Include(x => x.Car)
                .FirstOrDefaultAsync(
                    x => x.Id == request.Id &&
                         x.UserId == userId &&
                         x.EndKm == 0,
                    cancellationToken);

            if (reservation == null)
            {
                return result.AddError("Active reservation not found");
            }

            if (request.EndKm <= reservation.StartKm)
            {
                return result.AddError("End mileage must be greater than start mileage");
            }

            reservation.EndKm = request.EndKm;
            reservation.EndTime = System.DateTime.Now;

            reservation.Car.IsReserved = false;

            await _context.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}