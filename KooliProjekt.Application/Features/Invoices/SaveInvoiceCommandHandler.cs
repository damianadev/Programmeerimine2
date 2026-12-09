using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Invoices
{
    public class SaveInvoiceCommandHandler : IRequestHandler<SaveInvoiceCommand, OperationResult>
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IUserProvider _userProvider;

        public SaveInvoiceCommandHandler(IInvoiceRepository invoiceRepository, IUserProvider userProvider)
        {
            _invoiceRepository = invoiceRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(SaveInvoiceCommand request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            var result = new OperationResult();
            var value = await _invoiceRepository.GetByIdAsync(request.Id);

            if (request.Id == 0)
            {
                value = new Invoice();
            }
            else if (value == null)
            {
                return result.AddPropertyError("Id", "Cannot find invoice with ID " + request.Id);
            }

            value.Id = request.Id;
            value.InvoiceDate = request.InvoiceDate;
            value.DueTime = request.DueTime;
            value.Paid = request.Paid;
            value.UserId = request.UserId;

            if (request.Id == 0)
            {
                await _invoiceRepository.AddAsync(value);
            }
            else
            {
                await _invoiceRepository.UpdateAsync(value);
            }

            return result;
        }
    }
}
