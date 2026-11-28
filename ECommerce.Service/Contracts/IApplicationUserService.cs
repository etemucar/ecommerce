using System.Security.Claims;
using ECommerce.Core.Model;
using ECommerce.Core.Repository;
using ECommerce.Core.Security;
using ECommerce.Service.Dto;
using ECommerce.Service.Dto.Shared;


namespace ECommerce.Service.Contracts
{
    public interface IApplicationUserService : IRepository<ApplicationUser>
    {
        Task<AccessToken> AuthenticateAsync(string email, string password);
        Task<int> AddAsync(ApplicationUser entity);
        Task<AccessToken> CreateAccessTokenAsync(ApplicationUserDto userDto);
        AccessToken CreateAccessToken(ApplicationUserDto userDto);
        Task<AccessToken> CreateAccessTokenAsync(string userName, int userId, string userEMail);
        AccessToken CreateAccessToken(string userName, int userId, string userEMail);
        Task<AccessToken> CreateRefreshTokenAsync(int userId);
        AccessToken CreateRefreshToken(int userId);
        ClaimsPrincipal ValidateToken(string token);
        Task<int> CreateFromCredentialAsync(CredentialDto credential, int partyRoleId, int organizationId);

    }
}