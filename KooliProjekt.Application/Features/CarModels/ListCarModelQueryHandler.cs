using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.CarModels
{
    public class ListCarModelQueryHandler : IRequestHandler<ListCarModelQuery, OperationResult<PagedResult<CarModelDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListCarModelQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<CarModelDto>>> Handle(ListCarModelQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<CarModelDto>>();
            result.Value = PagedResult<CarModelDto>.Empty(request.PageSize);

            if ((request.Id.HasValue && request.Id.Value <= 0) ||
                (request.CarManufacturerId.HasValue && request.CarManufacturerId.Value <= 0) ||
                (request.TimePriceFrom.HasValue && request.TimePriceTo.HasValue && request.TimePriceFrom.Value > request.TimePriceTo.Value) ||
                (request.KmPriceFrom.HasValue && request.KmPriceTo.HasValue && request.KmPriceFrom.Value > request.KmPriceTo.Value))
            {
                return result;
            }

            var query = _dbContext.CarModels.AsQueryable();

            if (request.Id.HasValue)
            {
                query = query.Where(model => model.Id == request.Id.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim();
                query = query.Where(model => model.Name.Contains(name));
            }

            if (request.CarManufacturerId.HasValue)
            {
                query = query.Where(model => model.CarManufacturerId == request.CarManufacturerId.Value);
            }

            if (request.TimePriceFrom.HasValue)
            {
                query = query.Where(model => model.TimePrice >= request.TimePriceFrom.Value);
            }

            if (request.TimePriceTo.HasValue)
            {
                query = query.Where(model => model.TimePrice <= request.TimePriceTo.Value);
            }

            if (request.KmPriceFrom.HasValue)
            {
                query = query.Where(model => model.KmPrice >= request.KmPriceFrom.Value);
            }

            if (request.KmPriceTo.HasValue)
            {
                query = query.Where(model => model.KmPrice <= request.KmPriceTo.Value);
            }

            result.Value = await query
                .AsNoTracking()
                .OrderByDescending(model => model.Id)
                .Select(model => new CarModelDto
                {
                    Id = model.Id,
                    Name = model.Name,
                    CarManufacturerId = model.CarManufacturerId,
                    TimePrice = model.TimePrice,
                    KmPrice = model.KmPrice,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
