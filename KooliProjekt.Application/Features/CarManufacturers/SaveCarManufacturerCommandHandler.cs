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

namespace KooliProjekt.Application.Features.CarManufacturers
{
    public class SaveCarManufacturerCommandHandler : IRequestHandler<SaveCarManufacturerCommand, OperationResult>
    {
        private readonly ICarManufacturerRepository _carManufacturerRepository;
        private readonly IUserProvider _userProvider;

        public SaveCarManufacturerCommandHandler(ICarManufacturerRepository carManufacturerRepository, IUserProvider userProvider)
        {
            _carManufacturerRepository = carManufacturerRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(SaveCarManufacturerCommand request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            var result = new OperationResult();
            var value = await _carManufacturerRepository.GetByIdAsync(request.Id);

            if (value == null)
            {
                return result.AddPropertyError("Id", "Cannot find car manufacturer with ID " + request.Id);
            }

            value.Id = request.Id;
            value.Name = request.Name;

            await _carManufacturerRepository.UpdateAsync(value);

            return result;
        }
    }
}
