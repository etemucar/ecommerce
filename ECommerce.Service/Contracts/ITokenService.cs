using System.Security.Claims;
using ECommerce.Core.Model;
using ECommerce.Core.Security;

namespace ECommerce.Service.Contracts
{
    public interface ITokenService
    {
        AccessToken CreateAccessToken(ApplicationUser user);
        AccessToken CreateAccessToken(string userName, int userId, string userEMail);
        AccessToken CreateRefreshToken(int userId);
        ClaimsPrincipal ValidateToken(string token);


    }
}