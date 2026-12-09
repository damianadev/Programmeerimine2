using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Users
{
    public class SaveUserCommandHandler : IRequestHandler<SaveUserCommand, OperationResult>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserProvider _userProvider;

        public SaveUserCommandHandler(IUserRepository userRepository, IUserProvider userProvider)
        {
            _userRepository = userRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(SaveUserCommand request, CancellationToken cancellationToken)
        {
            var userId = _userProvider.UserId();

            var result = new OperationResult();
            var value = await _userRepository.GetByIdAsync(request.Id);

            if (request.Id == 0)
            {
                value = new User();
            }
            else if (value == null)
            {
                return result.AddPropertyError("Id", "Cannot find user with ID " + request.Id);
            }

            value.Id = request.Id;
            value.UserName = request.UserName;
            value.Email = request.Email;
            value.IsAdmin = request.IsAdmin;
            value.Password = request.Password;

            if (request.Id == 0)
            {
                await _userRepository.AddAsync(value);
            }
            else
            {
                await _userRepository.UpdateAsync(value);
            }

            return result;
        }
    }
}
