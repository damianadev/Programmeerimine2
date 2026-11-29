using KooliProjekt.Application.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace KooliProjekt.Application.Features.Public
{
    public class GetCarInformationQuery : IRequest<CarDto>
    {
        public int Id { get; set; }
    }
}
