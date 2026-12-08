using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Cars
{
    public class GetCarQueryHandler : IRequestHandler<GetCarQuery, OperationResult<CarDto>>
    {
        private readonly ICarRepository _carRepository;
        private readonly IUserProvider _userProvider;

        public GetCarQueryHandler(ICarRepository carRepository, IUserProvider userProvider)
        {
            _carRepository = carRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<CarDto>> Handle(GetCarQuery request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            var response = new OperationResult<CarDto>();
            var value = await _carRepository.GetByIdAsync(request.Id);

            response.Value = new CarDto
            {
                Id = value.Id,
                IsReserved = value.IsReserved,
                CarModelId = value.CarModelId
            };

            return response;
        }
    }
}
