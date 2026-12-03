using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Reservations
{
    public class SaveReservationCommandHandler : IRequestHandler<SaveReservationCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public SaveReservationCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(SaveReservationCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var userExists = await _dbContext.Reservations
                .AnyAsync(user => user.Id == request.Id);
            if (!userExists)
            {
                return result.AddPropertyError("Id", "Cannot find resrvation with ID " + request.Id);
            }

            var list = new Reservation();

            if (request.Id == 0)
            {
                _dbContext.Add(list);
            }
            else
            {
                list = await _dbContext.FindAsync<Reservation>(request.Id);
            }

            list.Id = request.Id;
            list.StartTime = request.StartTime;
            list.EndTime = request.EndTime;
            list.StartKm = request.StartKm;
            list.EndKm = request.EndKm;
            list.TimePrice = request.TimePrice;
            list.KmPrice = request.KmPrice;
            list.IsCancelled = request.IsCancelled;
            list.CarId = request.CarId;
            list.UserId = request.UserId;

            await _dbContext.SaveChangesAsync();

            return result;
        }
    }
}
