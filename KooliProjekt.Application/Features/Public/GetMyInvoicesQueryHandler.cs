using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class GetMyInvoicesQueryHandler : IRequestHandler<GetMyInvoicesQuery, List<InvoiceDto>>
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserProvider _userProvider;

        public GetMyInvoicesQueryHandler(
            ApplicationDbContext context,
            IUserProvider userProvider)
        {
            _context = context;
            _userProvider = userProvider;
        }

        public async Task<List<InvoiceDto>> Handle(
            GetMyInvoicesQuery request,
            CancellationToken cancellationToken)
        {
            var query = _context.Invoices
                .Where(x => x.UserId == _userProvider.UserId())
                .AsQueryable();

            if (request.Id.HasValue)
            {
                query = query.Where(x => x.Id == request.Id.Value);
            }

            if (request.Paid.HasValue)
            {
                query = query.Where(x => x.Paid == request.Paid.Value);
            }

            if (request.InvoiceDateFrom.HasValue)
            {
                query = query.Where(x => x.InvoiceDate >= request.InvoiceDateFrom.Value);
            }

            if (request.InvoiceDateTo.HasValue)
            {
                query = query.Where(x => x.InvoiceDate <= request.InvoiceDateTo.Value);
            }

            if (request.DueTimeFrom.HasValue)
            {
                query = query.Where(x => x.DueTime >= request.DueTimeFrom.Value);
            }

            if (request.DueTimeTo.HasValue)
            {
                query = query.Where(x => x.DueTime <= request.DueTimeTo.Value);
            }

            if ((request.Id.HasValue && request.Id.Value <= 0) ||
                (request.InvoiceDateFrom.HasValue && request.InvoiceDateTo.HasValue && request.InvoiceDateFrom > request.InvoiceDateTo) ||
                (request.DueTimeFrom.HasValue && request.DueTimeTo.HasValue && request.DueTimeFrom > request.DueTimeTo))
            {
                return new List<InvoiceDto>();
            }

            return await query
                .Select(x => new InvoiceDto
                {
                    Id = x.Id,
                    InvoiceDate = x.InvoiceDate,
                    DueTime = x.DueTime,
                    Paid = x.Paid,
                    UserId = x.UserId
                })
                .ToListAsync(cancellationToken);
        }
    }
}