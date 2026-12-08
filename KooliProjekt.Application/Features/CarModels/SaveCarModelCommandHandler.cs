using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.CarModels
{
    public class SaveCarModelCommandHandler : IRequestHandler<SaveCarModelCommand, OperationResult>
    {
        private readonly ICarModelRepository _carModelRepository;
        private readonly IUserProvider _userProvider;

        public SaveCarModelCommandHandler(ICarModelRepository carModelRepository, IUserProvider userProvider)
        {
            _carModelRepository = carModelRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(SaveCarModelCommand request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            var result = new OperationResult();
            var value = await _carModelRepository.GetByIdAsync(request.Id);

            if (value == null)
            {
                return result.AddPropertyError("Id", "Cannot find car model with ID " + request.Id);
            }

            value.Id = request.Id;
            value.Name = request.Name;
            value.CarManufacturerId = request.CarManufacturerId;
            value.TimePrice = request.TimePrice;
            value.KmPrice = request.KmPrice;

            await _carModelRepository.UpdateAsync(value);

            return result;
        }
    }
}
