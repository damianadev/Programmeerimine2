using System;
using System.Collections.Generic;
using KooliProjekt.Application.Dto;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class GetMyInvoicesQuery : IRequest<List<InvoiceDto>>
    {
        public int? Id { get; set; }
        public bool? Paid { get; set; }
        public DateTime? InvoiceDateFrom { get; set; }
        public DateTime? InvoiceDateTo { get; set; }
        public DateTime? DueTimeFrom { get; set; }
        public DateTime? DueTimeTo { get; set; }
    }
}