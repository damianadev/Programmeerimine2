using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Features.Users;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;

namespace KooliProjekt.Application.Features.Users
{
    public class GetUserQueryHandler : IRequestHandler<GetUserQuery, OperationResult<UserDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserProvider _userProvider;

        public GetUserQueryHandler(IUserRepository userRepository, IUserProvider userProvider)
        {
            _userRepository = userRepository;
            _userProvider = userProvider; 
        }

        public async Task<OperationResult<UserDto>> Handle(GetUserQuery request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            var response = new OperationResult<UserDto>();
            var value = await _userRepository.GetByIdAsync(request.Id);

            response.Value = new UserDto
            {
                Id = value.Id,
                UserName = value.UserName,
                Email = value.Email,
                IsAdmin = value.IsAdmin,
                Password = value.Password,
            };

            return response;
        }
    }
}
