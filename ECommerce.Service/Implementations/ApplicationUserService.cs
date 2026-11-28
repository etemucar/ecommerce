using ECommerce.Core.Data;
using ECommerce.Core.Model;
using ECommerce.Core.Security;
using ECommerce.Service.Dto;
using ECommerce.Service.Dto.Shared;
using ECommerce.Service.Contracts;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ECommerce.Data.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using ECommerce.Data;
using ECommerce.Core.Utils;

namespace ECommerce.Service.Implementations
{
    public class ApplicationUserService : Repository<ApplicationUser>, IApplicationUserService
    {

        private IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenService _tokenService;
        private readonly IUnitOfWork _unitOfWork;
        
        public ApplicationUserService(
            ECommerceDbContext context, IHttpContextAccessor httpContextAccessor,
            ILogger<Repository<ApplicationUser>> ilog, ITokenService tokenService,
            IUnitOfWork unitOfWork
        ) : base(context, httpContextAccessor, ilog)
        {
            //_mailService = mailService;
            _httpContextAccessor = httpContextAccessor;
            _tokenService = tokenService;
            _unitOfWork = unitOfWork;            
        }

        public async Task<AccessToken> AuthenticateAsync(string email, string password)
        {

            var userWithRelations = await FindOneSelectAsync(
                predicate: x => x.EMail == email && x.PartyRole.PartyRoleTypeId == 4,
                selector: x => new 
                {
                    x.Id,
                    x.EMail,
                    x.Password,
                    UserName = x.PartyRole.Individual.Name + " " + x.PartyRole.Individual.LastName
                },
                include: source => source.Include(p => p.PartyRole)
                                    .ThenInclude(pr => pr.Individual)
            );

            if (userWithRelations == null)
                return null;

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(password, userWithRelations.Password);
            if (!isPasswordValid)
                return null;


            var result = await CreateAccessTokenAsync(userWithRelations.UserName, userWithRelations.Id, userWithRelations.EMail);

            if (string.IsNullOrEmpty(result.Token))
                throw new Exception("token creation failed. ");

            return result;
        }

        public override async Task<int> AddAsync(ApplicationUser entity)
        {
            entity.Password = BCrypt.Net.BCrypt.HashPassword(entity.Password);
            return await base.AddAsync(entity);
            
        }

        public async Task<AccessToken> CreateAccessTokenAsync(ApplicationUserDto userDto)
        {
            var token = _tokenService.CreateAccessToken(userDto.ToEntity());
            return await Task.FromResult(token);
        }

        public AccessToken CreateAccessToken(ApplicationUserDto userDto)
        {
            var token = _tokenService.CreateAccessToken(userDto.ToEntity());
            return token;
        }

        public async Task<AccessToken> CreateAccessTokenAsync(string userName, int userId, string userEMail)
        {
            var token = _tokenService.CreateAccessToken(userName, userId, userEMail);
            return await Task.FromResult(token);
        }

        public AccessToken CreateAccessToken(string userName, int userId, string userEMail)
        {
            var token = _tokenService.CreateAccessToken(userName, userId, userEMail);
            return token;
        }

        public async Task<AccessToken> CreateRefreshTokenAsync(int userId)
        {
            var token = _tokenService.CreateRefreshToken(userId);
            return await Task.FromResult(token);
        }

        public AccessToken CreateRefreshToken(int userId)
        {
            var token = _tokenService.CreateRefreshToken(userId);
            return token;
        }

        public ClaimsPrincipal ValidateToken(string token)
        {
            var cpr = _tokenService.ValidateToken(token);
            return cpr;
            
        }

        public async Task<int> CreateFromCredentialAsync(CredentialDto credential, int partyRoleId, int organizationId)
        {
            var user = new ApplicationUser
            {
                OrganizationId = organizationId,
                PartyRoleId = partyRoleId,
                EMail = credential.Login,
                Password = BCrypt.Net.BCrypt.HashPassword(credential.Password),
                StatusId = Utilities.GetStatusIdFromState(credential.State)
            };

            this.Add(user);
            await _unitOfWork.SaveChangesAsync();
            return user.Id;
        }

    }
}