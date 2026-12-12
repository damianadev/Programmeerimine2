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

namespace KooliProjekt.Application.Features.Cars
{
    public class ListCarQueryHandler : IRequestHandler<ListCarQuery, OperationResult<PagedResult<CarDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListCarQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<CarDto>>> Handle(ListCarQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<CarDto>>();
            result.Value = PagedResult<CarDto>.Empty(request.PageSize);

            if ((request.Id.HasValue && request.Id.Value <= 0) ||
                (request.CarModelId.HasValue && request.CarModelId.Value <= 0))
            {
                return result;
            }

            var query = _dbContext.Cars.AsQueryable();

            if (request.Id.HasValue)
            {
                query = query.Where(car => car.Id == request.Id.Value);
            }

            if (request.IsReserved.HasValue)
            {
                query = query.Where(car => car.IsReserved == request.IsReserved.Value);
            }

            if (request.CarModelId.HasValue)
            {
                query = query.Where(car => car.CarModelId == request.CarModelId.Value);
            }

            result.Value = await query
                .AsNoTracking()
                .OrderByDescending(car => car.Id)
                .Select(car => new CarDto
                {
                    Id = car.Id,
                    IsReserved = car.IsReserved,
                    CarModelId = car.CarModelId,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
