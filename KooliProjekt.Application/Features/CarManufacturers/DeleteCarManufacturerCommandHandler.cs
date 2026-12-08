using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.CarManufacturers
{
    public class DeleteCarManufacturerCommandHandler : IRequestHandler<DeleteCarManufacturerCommand, OperationResult>
    {
        private readonly ICarManufacturerRepository _carManufacturerRepository;
        private readonly IUserProvider _userProvider;

        public DeleteCarManufacturerCommandHandler(ICarManufacturerRepository carManufacturerRepository, IUserProvider userProvider)
        {
            _carManufacturerRepository = carManufacturerRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(DeleteCarManufacturerCommand request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            await _carManufacturerRepository.DeleteAsync(request.Id);

            return new OperationResult();
        }
    }
}
