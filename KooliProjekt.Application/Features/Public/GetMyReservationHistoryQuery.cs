using KooliProjekt.Application.Dto;
using MediatR;
using System;
using System.Collections.Generic;

namespace KooliProjekt.Application.Features.Public
{
    public class GetMyReservationHistoryQuery : IRequest<List<ReservationDto>>
    {
        public int? Id { get; set; }
        public int? CarId { get; set; }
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