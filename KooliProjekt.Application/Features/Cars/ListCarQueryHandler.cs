using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Features.Cars;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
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
    public class ListCarQueryHandler : IRequestHandler<ListCarQuery, OperationResult<PagedResult<CarDto>>>
    {
        private readonly ICarRepository _carRepository;
        private readonly IUserProvider _userProvider;

        public ListCarQueryHandler(ICarRepository carRepository, IUserProvider userProvider)
        {
            _carRepository = carRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<CarDto>>> Handle(ListCarQuery request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            var result = new OperationResult<PagedResult<CarDto>>();
            var value = await _carRepository.ListAsync(request.Page, request.PageSize);
            var pagedResult = new PagedResult<CarDto>
            {
                CurrentPage = value.CurrentPage,
                PageSize = value.PageSize,
                PageCount = value.PageCount,
                RowCount = value.RowCount
            };

            pagedResult.Results = value.Results.Select(list => new CarDto
            {
                Id = list.Id,
                IsReserved = list.IsReserved,
                CarModelId = list.CarModelId
            }).ToList();

            result.Value = pagedResult;

            return result;
        }
    }
}
