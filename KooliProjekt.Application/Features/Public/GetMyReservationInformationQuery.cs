using System;
using System.Collections.Generic;
using System.Text;
using KooliProjekt.Application.Dto;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class GetReservationInformationQuery : IRequest<ReservationDto>
    {
        public int Id { get; set; }
    }
}
