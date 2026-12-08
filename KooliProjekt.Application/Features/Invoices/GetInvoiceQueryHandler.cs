using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.ClientModel.Primitives;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Invoices
{
    public class GetInvoiceQueryHandler : IRequestHandler<GetInvoiceQuery, OperationResult<InvoiceDto>>
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IUserProvider _userProvider;

        public GetInvoiceQueryHandler(IInvoiceRepository invoiceRepository, IUserProvider userProvider)
        {
            _invoiceRepository = invoiceRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<InvoiceDto>> Handle(GetInvoiceQuery request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            var response = new OperationResult<InvoiceDto>();
            var value = await _invoiceRepository.GetByIdAsync(request.Id);

            response.Value = new InvoiceDto
            {
                Id = value.Id,
                InvoiceDate = value.InvoiceDate,
                DueTime = value.DueTime,
                Paid = value.Paid,
                UserId = value.UserId,
            };

            return response;
        }
    }
}
