using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Public
{
    public class GetMyProfileQueryHandler : IRequestHandler<GetMyProfileQuery, UserDto>
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserProvider _userProvider;

        public GetMyProfileQueryHandler(
            ApplicationDbContext context,
            IUserProvider userProvider)
        {
            _context = context;
            _userProvider = userProvider;
        }

        public async Task<UserDto> Handle(GetMyProfileQuery request, CancellationToken cancellationToken)
        {
            return await _context.Users
                .Where(x => x.Id == _userProvider.UserId())
                .Select(x => new UserDto
                {
                    Id = x.Id,
                    UserName = x.UserName,
                    Email = x.Email
                })
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
