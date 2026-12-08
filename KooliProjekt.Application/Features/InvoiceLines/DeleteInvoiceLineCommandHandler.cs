using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Features.Invoices;
using KooliProjekt.Application.Infrastructure;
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
    public class DeleteInvoiceLineCommandHandler : IRequestHandler<DeleteInvoiceLineCommand, OperationResult>
    {
        private readonly IInvoiceLineRepository _invoiceLineRepository;
        private readonly IUserProvider _userProvider;

        public DeleteInvoiceLineCommandHandler(IInvoiceLineRepository invoiceLineRepository, IUserProvider userProvider)
        {
            _invoiceLineRepository = invoiceLineRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(DeleteInvoiceLineCommand request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            await _invoiceLineRepository.DeleteAsync(request.Id);

            return new OperationResult();
        }
    }
}
