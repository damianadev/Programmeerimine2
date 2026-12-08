using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Features.Users;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;

namespace KooliProjekt.Application.Features.Users
{
    public class ListUserQueryHandler : IRequestHandler<ListUserQuery, OperationResult<PagedResult<UserDto>>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserProvider _userProvider;

        public ListUserQueryHandler(IUserRepository userRepository, IUserProvider userProvider)
        {
            _userRepository = userRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<UserDto>>> Handle(ListUserQuery request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            var result = new OperationResult<PagedResult<UserDto>>();
            var value = await _userRepository.ListAsync(request.Page, request.PageSize);
            var pagedResult = new PagedResult<UserDto>
            {
                CurrentPage = value.CurrentPage,
                PageSize = value.PageSize,
                PageCount = value.PageCount,
                RowCount = value.RowCount
            };

            pagedResult.Results = value.Results.Select(list => new UserDto
            {
                Id = list.Id,
                UserName = list.UserName,
                Email = list.Email,
                Password = list.Password,
                IsAdmin = list.IsAdmin
            }).ToList();

            result.Value = pagedResult;

            return result;
        }
    }
}
