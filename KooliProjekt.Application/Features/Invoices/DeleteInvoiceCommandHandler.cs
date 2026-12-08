using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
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

namespace KooliProjekt.Application.Features.Invoices
{
    public class DeleteInvoiceCommandHandler : IRequestHandler<DeleteInvoiceCommand, OperationResult>
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IUserProvider _userProvider;

        public DeleteInvoiceCommandHandler(IInvoiceRepository invoiceRepository, IUserProvider userProvider)
        {
            _invoiceRepository = invoiceRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(DeleteInvoiceCommand request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            await _invoiceRepository.DeleteAsync(request.Id);

            return new OperationResult();
        }
    }
}
