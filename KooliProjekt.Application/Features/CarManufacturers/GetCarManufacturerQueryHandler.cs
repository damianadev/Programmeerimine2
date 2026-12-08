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

namespace KooliProjekt.Application.Features.CarManufacturers
{
    public class GetCarManufacturerQueryHandler : IRequestHandler<GetCarManufacturerQuery, OperationResult<CarManufacturerDto>>
    {
        private readonly ICarManufacturerRepository _carManufacturerRepository;
        private readonly IUserProvider _userProvider;

        public GetCarManufacturerQueryHandler(ICarManufacturerRepository carManufacturerRepository, IUserProvider userProvider)
        {
            _carManufacturerRepository = carManufacturerRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<CarManufacturerDto>> Handle(GetCarManufacturerQuery request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            var response = new OperationResult<CarManufacturerDto>();
            var value = await _carManufacturerRepository.GetByIdAsync(request.Id);

            response.Value = new CarManufacturerDto
            {
                Id = value.Id,
                Name = value.Name
            };

            return response;
        }
    }
}
