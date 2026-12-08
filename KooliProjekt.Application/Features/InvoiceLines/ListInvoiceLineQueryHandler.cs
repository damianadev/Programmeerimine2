using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Features.InvoiceLines;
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

namespace KooliProjekt.Application.Features.InvoiceLines
{
    public class ListInvoiceLineQueryHandler : IRequestHandler<ListInvoiceLineQuery, OperationResult<PagedResult<InvoiceLineDto>>>
    {
        private readonly IInvoiceLineRepository _invoiceLineRepository;
        private readonly IUserProvider _userProvider;

        public ListInvoiceLineQueryHandler(IInvoiceLineRepository invoiceLineRepository, IUserProvider userProvider)
        {
            _invoiceLineRepository = invoiceLineRepository;
            _userProvider = userProvider;
        }
        public async Task<OperationResult<PagedResult<InvoiceLineDto>>> Handle(ListInvoiceLineQuery request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            var result = new OperationResult<PagedResult<InvoiceLineDto>>();
            var value = await _invoiceLineRepository.ListAsync(request.Page, request.PageSize);
            var pagedResult = new PagedResult<InvoiceLineDto>
            {
                CurrentPage = value.CurrentPage,
                PageSize = value.PageSize,
                PageCount = value.PageCount,
                RowCount = value.RowCount
            };

            pagedResult.Results = value.Results.Select(list => new InvoiceLineDto
            {
                Id = list.Id,
                Description = list.Description,
                Total = list.Total,
                ReservationId = list.ReservationId
            }).ToList();

            result.Value = pagedResult;

            return result;
        }
    }
}
