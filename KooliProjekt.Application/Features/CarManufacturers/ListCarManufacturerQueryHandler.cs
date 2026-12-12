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

namespace KooliProjekt.Application.Features.CarManufacturers
{
    public class ListCarManufacturerQueryHandler : IRequestHandler<ListCarManufacturerQuery, OperationResult<PagedResult<CarManufacturerDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListCarManufacturerQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<CarManufacturerDto>>> Handle(ListCarManufacturerQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<CarManufacturerDto>>();
            result.Value = PagedResult<CarManufacturerDto>.Empty(request.PageSize);

            if (request.Id.HasValue && request.Id.Value <= 0)
            {
                return result;
            }

            var query = _dbContext.CarManufacturers.AsQueryable();

            if (request.Id.HasValue)
            {
                query = query.Where(manufacturer => manufacturer.Id == request.Id.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim();
                query = query.Where(manufacturer => manufacturer.Name.Contains(name));
            }

            result.Value = await query
                .AsNoTracking()
                .OrderByDescending(manufacturer => manufacturer.Id)
                .Select(manufacturer => new CarManufacturerDto
                {
                    Id = manufacturer.Id,
                    Name = manufacturer.Name,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
