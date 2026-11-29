using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class UpdateMyProfileCommandHandler : IRequestHandler<UpdateMyProfileCommand, OperationResult>
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserProvider _userProvider;

        public UpdateMyProfileCommandHandler(
            ApplicationDbContext context,
            IUserProvider userProvider)
        {
            _context = context;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(
            UpdateMyProfileCommand request,
            CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var user = await _context.Users
                .FirstOrDefaultAsync(
                    x => x.Id == _userProvider.UserId(),
                    cancellationToken);

            if (user == null)
            {
                return result.AddError("User not found");
            }

            user.UserName = request.UserName;
            user.Email = request.Email;

            await _context.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}