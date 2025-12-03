using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Udemy.Domain.Entities;

namespace Udemy.Application.Token
{
    public interface IRefreshTokenService
    {
        Task<RefreshToken> GenerateAsync(string userId, string ip);
        Task<RefreshToken?> ValidateAsync(string plainToken);
        Task RevokeAsync(RefreshToken token, string ip);
        Task RotateAsync(RefreshToken oldToken, RefreshToken newToken);
    }
}
