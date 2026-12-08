using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Features.Invoices;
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

namespace KooliProjekt.Application.Features.Invoices
{
    public class ListInvoiceQueryHandler : IRequestHandler<ListInvoiceQuery, OperationResult<PagedResult<InvoiceDto>>>
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IUserProvider _userProvider;

        public ListInvoiceQueryHandler(IInvoiceRepository invoiceRepository, IUserProvider userProvider)
        {
            _invoiceRepository = invoiceRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<InvoiceDto>>> Handle(ListInvoiceQuery request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            var result = new OperationResult<PagedResult<InvoiceDto>>();
            var value = await _invoiceRepository.ListAsync(request.Page, request.PageSize);
            var pagedResult = new PagedResult<InvoiceDto>
            {
                CurrentPage = value.CurrentPage,
                PageSize = value.PageSize,
                PageCount = value.PageCount,
                RowCount = value.RowCount
            };

            pagedResult.Results = value.Results.Select(list => new InvoiceDto
            {
                Id = list.Id,
                InvoiceDate = list.InvoiceDate,
                DueTime = list.DueTime,
                Paid = list.Paid,
                UserId = list.UserId,
            }).ToList();

            result.Value = pagedResult;

            return result;
        }
    }
}
