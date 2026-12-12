using System;
using System.Collections.Generic;
using System.Text;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.Identity.Client;

namespace KooliProjekt.Application.Features.Reservations
{
    public class ListReservationQuery : IRequest<OperationResult<PagedResult<ReservationDto>>>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }

        public int? Id { get; set; }
        public int? CarId { get; set; }
        public int? UserId { get; set; }
        public bool? IsCancelled { get; set; }

        public DateTime? StartTimeFrom { get; set; }
        public DateTime? StartTimeTo { get; set; }

        public DateTime? EndTimeFrom { get; set; }
        public DateTime? EndTimeTo { get; set; }

        public decimal? StartKmFrom { get; set; }
        public decimal? StartKmTo { get; set; }

        public decimal? EndKmFrom { get; set; }
        public decimal? EndKmTo { get; set; }
    }
}
