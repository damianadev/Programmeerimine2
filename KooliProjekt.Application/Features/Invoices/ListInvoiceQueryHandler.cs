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

namespace KooliProjekt.Application.Features.Invoices
{
    public class ListInvoiceQueryHandler : IRequestHandler<ListInvoiceQuery, OperationResult<PagedResult<InvoiceDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListInvoiceQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<InvoiceDto>>> Handle(ListInvoiceQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<InvoiceDto>>();
            result.Value = PagedResult<InvoiceDto>.Empty(request.PageSize);

            if ((request.Id.HasValue && request.Id.Value <= 0) ||
                (request.UserId.HasValue && request.UserId.Value <= 0) ||
                (request.InvoiceDateFrom.HasValue && request.InvoiceDateTo.HasValue && request.InvoiceDateFrom.Value > request.InvoiceDateTo.Value) ||
                (request.DueTimeFrom.HasValue && request.DueTimeTo.HasValue && request.DueTimeFrom.Value > request.DueTimeTo.Value))
            {
                return result;
            }

            var query = _dbContext.Invoices.AsQueryable();

            if (request.Id.HasValue)
            {
                query = query.Where(invoice => invoice.Id == request.Id.Value);
            }

            if (request.UserId.HasValue)
            {
                query = query.Where(invoice => invoice.UserId == request.UserId.Value);
            }

            if (request.Paid.HasValue)
            {
                query = query.Where(invoice => invoice.Paid == request.Paid.Value);
            }

            if (request.InvoiceDateFrom.HasValue)
            {
                query = query.Where(invoice => invoice.InvoiceDate >= request.InvoiceDateFrom.Value);
            }

            if (request.InvoiceDateTo.HasValue)
            {
                query = query.Where(invoice => invoice.InvoiceDate <= request.InvoiceDateTo.Value);
            }

            if (request.DueTimeFrom.HasValue)
            {
                query = query.Where(invoice => invoice.DueTime >= request.DueTimeFrom.Value);
            }

            if (request.DueTimeTo.HasValue)
            {
                query = query.Where(invoice => invoice.DueTime <= request.DueTimeTo.Value);
            }

            result.Value = await query
                .AsNoTracking()
                .OrderByDescending(invoice => invoice.Id)
                .Select(invoice => new InvoiceDto
                {
                    Id = invoice.Id,
                    InvoiceDate = invoice.InvoiceDate,
                    DueTime = invoice.DueTime,
                    Paid = invoice.Paid,
                    UserId = invoice.UserId,
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
