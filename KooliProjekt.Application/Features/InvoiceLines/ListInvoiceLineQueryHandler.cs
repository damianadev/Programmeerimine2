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

namespace KooliProjekt.Application.Features.InvoiceLines
{
    public class ListInvoiceLineQueryHandler : IRequestHandler<ListInvoiceLineQuery, OperationResult<PagedResult<InvoiceLineDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListInvoiceLineQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<InvoiceLineDto>>> Handle(ListInvoiceLineQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<InvoiceLineDto>>();
            result.Value = PagedResult<InvoiceLineDto>.Empty(request.PageSize);

            if ((request.Id.HasValue && request.Id.Value <= 0) ||
                (request.ReservationId.HasValue && request.ReservationId.Value <= 0) ||
                (request.TotalFrom.HasValue && request.TotalTo.HasValue && request.TotalFrom.Value > request.TotalTo.Value))
            {
                return result;
            }

            var query = _dbContext.InvoiceLines.AsQueryable();

            if (request.Id.HasValue)
            {
                query = query.Where(line => line.Id == request.Id.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Description))
            {
                var description = request.Description.Trim();
                query = query.Where(line => line.Description.Contains(description));
            }

            if (request.ReservationId.HasValue)
            {
                query = query.Where(line => line.ReservationId == request.ReservationId.Value);
            }

            if (request.TotalFrom.HasValue)
            {
                query = query.Where(line => line.Total >= request.TotalFrom.Value);
            }

            if (request.TotalTo.HasValue)
            {
                query = query.Where(line => line.Total <= request.TotalTo.Value);
            }

            result.Value = await query
                .AsNoTracking()
                .OrderByDescending(line => line.Id)
                .Select(line => new InvoiceLineDto
                {
                    Id = line.Id,
                    Description = line.Description,
                    Total = line.Total,
                    ReservationId = line.ReservationId,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
