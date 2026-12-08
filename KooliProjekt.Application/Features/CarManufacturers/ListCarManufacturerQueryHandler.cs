using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Features.CarManufacturers;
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

namespace KooliProjekt.Application.Features.CarManufacturers
{
    public class ListCarManufacturerQueryHandler : IRequestHandler<ListCarManufacturerQuery, OperationResult<PagedResult<CarManufacturerDto>>>
    {
        private readonly ICarManufacturerRepository _carManufacturerRepository;
        private readonly IUserProvider _userProvider;

        public ListCarManufacturerQueryHandler(ICarManufacturerRepository carManufacturerRepository, IUserProvider userProvider)
        {
            _carManufacturerRepository = carManufacturerRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<CarManufacturerDto>>> Handle(ListCarManufacturerQuery request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            var result = new OperationResult<PagedResult<CarManufacturerDto>>();
            var value = await _carManufacturerRepository.ListAsync(request.Page, request.PageSize);
            var pagedResult = new PagedResult<CarManufacturerDto>
            {
                CurrentPage = value.CurrentPage,
                PageSize = value.PageSize,
                PageCount = value.PageCount,
                RowCount = value.RowCount
            };

            pagedResult.Results = value.Results.Select(list => new CarManufacturerDto
            {
                Id = list.Id,
                Name = list.Name
            }).ToList();

            result.Value = pagedResult;

            return result;
        }
    }
}
