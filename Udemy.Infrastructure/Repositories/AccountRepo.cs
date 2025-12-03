using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Udemy.Application.Contracts;
using Udemy.Application.Dtos.UserDto;
using Udemy.Domain.Entities;
using Udemy.Infrastructure.DbContext;

namespace Udemy.Infrastructure.Repositories
{
    public class AccountRepo : IAccountRepo
    {
        private MyDbContext context;

        public AccountRepo(MyDbContext mycontwxt)
        {
            context = mycontwxt;
        }

        public Task LogIn(LoginDto loginDto)
        {
            throw new NotImplementedException();
        }

        public async Task Register(UserApp user )
        {
            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();

        }



    }
}
