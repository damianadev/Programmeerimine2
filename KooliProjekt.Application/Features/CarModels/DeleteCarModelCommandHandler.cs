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

namespace KooliProjekt.Application.Features.CarModels
{
    public class DeleteCarModelCommandHandler : IRequestHandler<DeleteCarModelCommand, OperationResult>
    {
        private readonly ICarModelRepository _carModelRepository;
        private readonly IUserProvider _userProvider;

        public DeleteCarModelCommandHandler(ICarModelRepository carModelRepository, IUserProvider userProvider)
        {
            _carModelRepository = carModelRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(DeleteCarModelCommand request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            await _carModelRepository.DeleteAsync(request.Id);

            return new OperationResult();
        }
    }
}
