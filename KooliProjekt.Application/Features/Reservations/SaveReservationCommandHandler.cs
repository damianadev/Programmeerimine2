using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Reservations
{
    public class SaveReservationCommandHandler : IRequestHandler<SaveReservationCommand, OperationResult>
    {
        private readonly IReservationRepository _reservationRepository;
        private readonly IUserProvider _userProvider;

        public SaveReservationCommandHandler(IReservationRepository reservationRepository, IUserProvider userProvider)
        {
            _reservationRepository = reservationRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(SaveReservationCommand request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            var result = new OperationResult();
            var value = await _reservationRepository.GetByIdAsync(request.Id);

            if (request.Id == 0)
            {
                value = new Reservation();
            }
            else if (value == null)
            {
                return result.AddPropertyError("Id", "Cannot find reservation with ID " + request.Id);
            }

            value.Id = request.Id;
            value.StartTime = request.StartTime;
            value.EndTime = request.EndTime;
            value.StartKm = request.StartKm;
            value.EndKm = request.EndKm;
            value.TimePrice = request.TimePrice;
            value.KmPrice = request.KmPrice;
            value.IsCancelled = request.IsCancelled;
            value.CarId = request.CarId;
            value.UserId = request.UserId;

            if (request.Id == 0)
            {
                await _reservationRepository.AddAsync(value);
            }
            else
            {
                await _reservationRepository.UpdateAsync(value);
            }

            return result;
        }
    }
}
