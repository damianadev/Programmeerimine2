using System;
using System.Collections.Generic;
using System.Text;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.Identity.Client;

namespace KooliProjekt.Application.Features.InvoiceLines
{
    public class ListInvoiceLineQuery : IRequest<OperationResult<PagedResult<InvoiceLineDto>>>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }

        public int? Id { get; set; }
        public string Description { get; set; }
        public int? ReservationId { get; set; }

        public decimal? TotalFrom { get; set; }
        public decimal? TotalTo { get; set; }
    }
}
