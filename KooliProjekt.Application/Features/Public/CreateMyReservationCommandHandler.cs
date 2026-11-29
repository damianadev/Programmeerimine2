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
    public class CreateMyReservationCommandHandler
        : IRequestHandler<CreateMyReservationCommand, OperationResult>
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserProvider _userProvider;

        public CreateMyReservationCommandHandler(
            ApplicationDbContext context,
            IUserProvider userProvider)
        {
            _context = context;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(
            CreateMyReservationCommand request,
            CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            if (request.EndTime <= request.StartTime)
            {
                return result.AddError("End time must be after start time");
            }

            var car = await _context.Cars
                .Include(x => x.CarModel)
                .FirstOrDefaultAsync(
                    x => x.Id == request.CarId,
                    cancellationToken);

            if (car == null)
            {
                return result.AddError("Car not found");
            }

            if (car.IsReserved)
            {
                return result.AddError("Car is already reserved");
            }

            var reservation = new Reservation
            {
                CarId = car.Id,
                UserId = _userProvider.UserId() ?? 0,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                TimePrice = car.CarModel.TimePrice,
                KmPrice = car.CarModel.KmPrice
            };

            car.IsReserved = true;

            _context.Reservations.Add(reservation);

            await _context.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}
