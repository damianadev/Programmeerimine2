using System;
using System.Collections.Generic;
using System.Text;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class CompleteMyReservationCommand : IRequest<OperationResult>
    {
        public int Id { get; set; }
        public decimal EndKm { get; set; }
    }
}