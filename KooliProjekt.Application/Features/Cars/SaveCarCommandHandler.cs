using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Cars
{
    public class SaveCarCommandHandler : IRequestHandler<SaveCarCommand, OperationResult>
    {
        private readonly ICarRepository _carRepository;
        private readonly IUserProvider _userProvider;

        public SaveCarCommandHandler(ICarRepository carRepository, IUserProvider userProvider)
        {
            _carRepository = carRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(SaveCarCommand request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            var result = new OperationResult();
            var value = await _carRepository.GetByIdAsync(request.Id);

            if (request.Id == 0)
            {
                value = new Car();
            }
            else if (value == null)
            {
                return result.AddPropertyError("Id", "Cannot find car with ID " + request.Id);
            }

            value.Id = request.Id;
            value.IsReserved = request.IsReserved;
            value.CarModelId = request.CarModelId;

            if (request.Id == 0)
            {
                await _carRepository.AddAsync(value);
            }
            else
            {
                await _carRepository.UpdateAsync(value);
            }

            return result;
        }
    }
}
