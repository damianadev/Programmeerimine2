using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override async Task<User> GetByIdAsync(int id)
        {
            return await DbContext.FindAsync<User>(id);
        }
    }
}
