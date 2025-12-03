using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Udemy.Application.Contracts;
using Udemy.Domain.Entities;

namespace Udemy.Application.Token
{
    public class RefreshTokenService : IRefreshTokenService
    {
        private readonly IRefreshTokenRepository _repo;

        public RefreshTokenService(IRefreshTokenRepository repo)
        {
            _repo = repo;
        }

        public async Task<RefreshToken> GenerateAsync(string userId, string ip)
        {
            string plaintoken = TokenHelpers.RandomTokenString();
            string hash = TokenHelpers.ComputeSha256Hash(plaintoken);

            var token = new RefreshToken
            {
                TokenHash = hash,
                PlainToken = plaintoken,
                Created = DateTime.UtcNow,
                Expires = DateTime.UtcNow.AddDays(30),
                CreatedByIp = ip,
                UserId = userId
            };


            await _repo.AddAsync(token);
            await _repo.SaveAsync();

            return token;


        }

        public async Task RevokeAsync(RefreshToken token, string ip)
        {
            token.Revoked = DateTime.UtcNow;
            token.RevokedByIp = ip;
            await _repo.SaveAsync();

        }

        public async Task RotateAsync(RefreshToken oldToken, RefreshToken newToken)
        {
            oldToken.Revoked = DateTime.UtcNow;
            oldToken.ReplacedByTokenHash = newToken.TokenHash;

            await _repo.SaveAsync();

        }

        public async Task<RefreshToken?> ValidateAsync(string plainToken)
        {
            string hash = TokenHelpers.ComputeSha256Hash(plainToken);
            return await _repo.GetByTokenHashAsync(hash);
        }
    }
}
