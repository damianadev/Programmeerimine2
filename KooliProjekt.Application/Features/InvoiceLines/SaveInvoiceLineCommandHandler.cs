using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.InvoiceLines
{
    public class SaveInvoiceLineCommandHandler : IRequestHandler<SaveInvoiceLineCommand, OperationResult>
    {
        private readonly IInvoiceLineRepository _invoiceLineRepository;
        private readonly IUserProvider _userProvider;

        public SaveInvoiceLineCommandHandler(IInvoiceLineRepository invoiceLineRepository, IUserProvider userProvider)
        {
            _invoiceLineRepository = invoiceLineRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(SaveInvoiceLineCommand request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            var result = new OperationResult();
            var value = await _invoiceLineRepository.GetByIdAsync(request.Id);

            if (request.Id == 0)
            {
                value = new InvoiceLine();
            }
            else if (value == null)
            {
                return result.AddPropertyError("Id", "Cannot find invoice line with ID " + request.Id);
            }

            value.Id = request.Id;
            value.Description = request.Description;
            value.Total = request.Total;
            value.ReservationId = request.ReservationId;

            if (request.Id == 0)
            {
                await _invoiceLineRepository.AddAsync(value);
            }
            else
            {
                await _invoiceLineRepository.UpdateAsync(value);
            }

            return result;
        }
    }
}
