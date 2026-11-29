using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.Features.Public
{
    public class UpdateMyProfileCommand : IRequest<OperationResult>
    {
        public string UserName { get; set; }
        public string Email { get; set; }
    }
}