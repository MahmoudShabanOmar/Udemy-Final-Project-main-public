using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Udemy.Application.Dtos.UserDto;
using Udemy.Domain.Entities;

namespace Udemy.Application.Contracts
{
    public interface IAccountRepo
    {
        public Task Register(UserApp user);
        public Task LogIn(LoginDto loginDto);

    }
}
