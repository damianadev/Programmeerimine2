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
    public class GetMyInvoiceInformationQueryHandler
        : IRequestHandler<GetMyInvoiceInformationQuery, InvoiceDto>
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserProvider _userProvider;

        public GetMyInvoiceInformationQueryHandler(
            ApplicationDbContext context,
            IUserProvider userProvider)
        {
            _context = context;
            _userProvider = userProvider;
        }

        public async Task<InvoiceDto> Handle(
            GetMyInvoiceInformationQuery request,
            CancellationToken cancellationToken)
        {
            return await _context.Invoices
                .Where(x => x.Id == request.Id &&
                            x.UserId == _userProvider.UserId())
                .Select(x => new InvoiceDto
                {
                    Id = x.Id,
                    InvoiceDate = x.InvoiceDate,
                    DueTime = x.DueTime,
                    Paid = x.Paid,
                    UserId = x.UserId
                })
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
