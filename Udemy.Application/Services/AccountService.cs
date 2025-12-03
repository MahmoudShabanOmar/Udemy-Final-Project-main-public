using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Udemy.Application.Dtos.UserDto;
using Udemy.Application.Interfaces;
using Udemy.Application.Shared;
using Udemy.Application.Token;
using Udemy.Domain.Entities;

namespace Udemy.Application.Services
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<UserApp> manger;
        private readonly IConfiguration config;
        private readonly IRefreshTokenService _refreshTokenService;



        public AccountService(UserManager<UserApp> _manager, IConfiguration _config,IRefreshTokenService refreshTokenService)
        {
            manger = _manager;
            config = _config;
            _refreshTokenService = refreshTokenService;

        }

        public async Task<Result<LoginResponseDto>> Login(LoginDto loginDto, string ip)
        {
            var user = await manger.FindByEmailAsync(loginDto.Email);

            if (user == null)
                return Result<LoginResponseDto>.Failure("Invalid email or password");

            var passwordValid = await manger.CheckPasswordAsync(user, loginDto.Password);

            if (!passwordValid)
                return Result<LoginResponseDto>.Failure("Invalid email or password");

            var token = GenerateJwtToken(user);

            var refreshToken = await _refreshTokenService.GenerateAsync(user.Id, ip);

            var response = new LoginResponseDto
            {
                JwtToken = token,
                RefreshToken = refreshToken.PlainToken
            };

            return  Result<LoginResponseDto>.Success(response);

        }

        public async Task<Result> Register(RegisterDto registerDto)
        {
            var existing = await manger.FindByEmailAsync(registerDto.Email);

            if (existing != null)
                return Result.Failure("Email already exists");


            var user = new UserApp
            {
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                Email = registerDto.Email,
                UserName = registerDto.Email
            };

            var createResult = await manger.CreateAsync(user, registerDto.Password);

            if(!createResult.Succeeded)
            {
                var error = createResult.Errors.Select(e=>e.Description).ToList();
                return Result.Failure(error);
            }

            return Result.Success();


        }



        public async Task<Result<LoginResponseDto>> RefreshToken(string token, string ip)
        {
            var existingToken = await _refreshTokenService.ValidateAsync(token);

            if (existingToken == null || !existingToken.IsActive)
                return Result<LoginResponseDto>.Failure("Invalid or expired refresh token");

            var user = await manger.FindByIdAsync(existingToken.UserId);

            if (user == null)
                return Result<LoginResponseDto>.Failure("User not found");

            var jwtToken = GenerateJwtToken(user);

            var newRefreshToken = await _refreshTokenService.GenerateAsync(user.Id, ip);

            await _refreshTokenService.RevokeAsync(existingToken, ip);

            var response = new LoginResponseDto
            {
                JwtToken = jwtToken,
                RefreshToken = newRefreshToken.PlainToken
            };

            return Result<LoginResponseDto>.Success(response);
        }






        private string GenerateJwtToken(UserApp user)
        {
            var jwtSettings = config.GetSection("JwtSettings");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);



            List<Claim> claims = new List<Claim>()
            {
                new Claim (ClaimTypes.Name, user.FirstName),
                new Claim (ClaimTypes.Email, user.Email),
                new Claim (ClaimTypes.NameIdentifier,user.Id),
                /////
                
                new Claim (JwtRegisteredClaimNames.Sub,user.Id),
                new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString())
            };

            //var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_config["jwt:key"]));

            var token = new JwtSecurityToken(
                claims: claims,
                issuer: jwtSettings["issuer"],
                audience: jwtSettings["audiunce"],
                //expires: DateTime.Now.AddHours(2)
                expires: DateTime.UtcNow.AddMinutes(int.Parse(jwtSettings["AccessTokenExpirationMinutes"])),
                //signingCredentials: new SigningCredentials(key ,SecurityAlgorithms.HmacSha256)
                signingCredentials: creds
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


    }
}
