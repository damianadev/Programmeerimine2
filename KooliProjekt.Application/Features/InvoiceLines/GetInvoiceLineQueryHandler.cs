using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.InvoiceLines
{
    public class GetInvoiceLineQueryHandler : IRequestHandler<GetInvoiceLineQuery, OperationResult<InvoiceLineDto>>
    {
        private readonly IInvoiceLineRepository _invoiceLineRepository;
        private readonly IUserProvider _userProvider;

        public GetInvoiceLineQueryHandler(IInvoiceLineRepository invoiceLineRepository, IUserProvider userProvider)
        {
            _invoiceLineRepository = invoiceLineRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<InvoiceLineDto>> Handle(GetInvoiceLineQuery request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            var response = new OperationResult<InvoiceLineDto>();
            var value = await _invoiceLineRepository.GetByIdAsync(request.Id);

            response.Value = new InvoiceLineDto
            {
                Id = value.Id,
                Description = value.Description,
                Total = value.Total,
                ReservationId = value.ReservationId
            };

            return response;
        }
    }
}
