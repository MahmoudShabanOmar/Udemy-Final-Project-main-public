using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Udemy.Application.Dtos.UserDto;
using Udemy.Application.Shared;

namespace Udemy.Application.Interfaces
{
    public interface IAccountService
    {
        public Task<Result> Register(RegisterDto registerDto);
       public Task<Result<LoginResponseDto>> Login(LoginDto loginDto,string id);
        Task<Result<LoginResponseDto>> RefreshToken(string token, string ip);


    }
}
