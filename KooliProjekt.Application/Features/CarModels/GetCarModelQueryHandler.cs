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

namespace KooliProjekt.Application.Features.CarModels
{
    public class GetCarModelQueryHandler : IRequestHandler<GetCarModelQuery, OperationResult<CarModelDto>>
    {
        private readonly ICarModelRepository _carModelRepository;
        private readonly IUserProvider _userProvider;

        public GetCarModelQueryHandler(ICarModelRepository carModelRepository, IUserProvider userProvider)
        {
            _carModelRepository = carModelRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<CarModelDto>> Handle(GetCarModelQuery request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            var response = new OperationResult<CarModelDto>();
            var value = await _carModelRepository.GetByIdAsync(request.Id);

            response.Value = new CarModelDto
            {
                Id = value.Id,
                Name = value.Name,
                CarManufacturerId = value.CarManufacturerId,
                TimePrice = value.TimePrice,
                KmPrice = value.KmPrice
            };

            return response;
        }
    }
}
