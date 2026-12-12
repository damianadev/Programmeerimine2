using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Users
{
    public class ListUserQueryHandler : IRequestHandler<ListUserQuery, OperationResult<PagedResult<UserDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListUserQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<UserDto>>> Handle(ListUserQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<UserDto>>();
            result.Value = PagedResult<UserDto>.Empty(request.PageSize);

            if (request.Id <= 0)
            {
                return result;
            }

            var query = _dbContext.Users.AsQueryable();

            if (request.Id.HasValue)
            {
                query = query.Where(user => user.Id == request.Id.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.UserName))
            {
                var cleanedUserName = request.UserName.Trim();
                query = query.Where(user => user.UserName.Contains(cleanedUserName));
            }

            if (!string.IsNullOrWhiteSpace(request.Email))
            {
                var cleanedEmail = request.Email.Trim();
                query = query.Where(user => user.Email.Contains(cleanedEmail));
            }

            if (request.IsAdmin.HasValue)
            {
                query = query.Where(user => user.IsAdmin == request.IsAdmin.Value);
            }

            result.Value = await query
                .OrderByDescending(user => user.Id)
                .AsNoTracking()
                .Select(user => new UserDto
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    IsAdmin = user.IsAdmin,
                    Password = user.Password
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
