using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Features.CarModels;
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

namespace KooliProjekt.Application.Features.CarModels
{
    public class ListCarModelQueryHandler : IRequestHandler<ListCarModelQuery, OperationResult<PagedResult<CarModelDto>>>
    {
        private readonly ICarModelRepository _carModelRepository;
        private readonly IUserProvider _userProvider;

        public ListCarModelQueryHandler(ICarModelRepository carModelRepository, IUserProvider userProvider)
        {
            _carModelRepository = carModelRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<CarModelDto>>> Handle(ListCarModelQuery request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            var result = new OperationResult<PagedResult<CarModelDto>>();
            var value = await _carModelRepository.ListAsync(request.Page, request.PageSize);
            var pagedResult = new PagedResult<CarModelDto>
            {
                CurrentPage = value.CurrentPage,
                PageSize = value.PageSize,
                PageCount = value.PageCount,
                RowCount = value.RowCount
            };

            pagedResult.Results = value.Results.Select(list => new CarModelDto
            {
                Id = list.Id,
                Name = list.Name,
                CarManufacturerId = list.CarManufacturerId,
                TimePrice = list.TimePrice,
                KmPrice = list.KmPrice
            }).ToList();

            result.Value = pagedResult;

            return result;
        }
    }
}
