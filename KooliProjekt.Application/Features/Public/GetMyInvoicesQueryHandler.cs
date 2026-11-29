using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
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
            return await _context.Invoices
                .Where(x => x.UserId == _userProvider.UserId())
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
