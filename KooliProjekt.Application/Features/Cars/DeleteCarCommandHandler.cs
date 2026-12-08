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

namespace KooliProjekt.Application.Features.Cars
{
    public class DeleteCarCommandHandler : IRequestHandler<DeleteCarCommand, OperationResult>
    {
        private readonly ICarRepository _carRepository;
        private readonly IUserProvider _userProvider;

        public DeleteCarCommandHandler(ICarRepository carRepository, IUserProvider userProvider)
        {
            _carRepository = carRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(DeleteCarCommand request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            await _carRepository.DeleteAsync(request.Id);

            return new OperationResult();
        }
    }
}
