using ECommerce.Core.Model;
using ECommerce.Service.Contracts;
using ECommerce.Service.Dto.Request;
using ECommerce.Service.Dto.Shared;
using ECommerce.Core.Data;
using ECommerce.Core.Converter;
using ECommerce.Service.Dto;
using ECommerce.Core.Repository;
using ECommerce.Data;
using ECommerce.Data.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;


namespace ECommerce.Service.Implementations
{
    public class PartyRoleService : Repository<PartyRole>,IPartyRoleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IndividualService _individualService;
        private readonly IOrganizationService _organizationService;
        private readonly IPartyRoleTypeService _partyRoleTypeService;
        private readonly IContactMediumService _contactMediumService;

        public PartyRoleService(
            ECommerceDbContext context, 
            IHttpContextAccessor httpContextAccessor, 
            ILogger<IRepository<PartyRole>> logger,
            IUnitOfWork unitOfWork,
            IndividualService individualService,
            IOrganizationService organizationService,
            IPartyRoleTypeService partyRoleTypeService,
            IContactMediumService contactMediumService
        )
        : base(context, httpContextAccessor, logger)
        {
            _unitOfWork = unitOfWork;
            _individualService = individualService;
            _organizationService = organizationService;
            _partyRoleTypeService = partyRoleTypeService;
            _contactMediumService = contactMediumService;
        }


        public async Task<PartyRoleDto> CreatePartyRoleWithContactMediumsAsync(CreatePartyRoleRequest request, int organizationId)
        {
            await using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                // 1. PartyRoleType bul
                var partyRoleType = await _partyRoleTypeService.FindOneAsync(x => x.PartyRoleTypeCd == request.Role)
                    ?? throw new Exception("Party:006:Party role type not found");

                var partyRoleDto = new PartyRoleDto
                {
                    PartyRoleTypeId = partyRoleType.Id,
                    OrganizationId = organizationId
                };

                // 2. EngagedParty kontrolü ve PartyId doldurma
                if (request.EngagedParty.PartyOrPartyRole.ReferredType == "Individual")
                {
                    var individual = await _individualService.FindOneAsync(x => x.Id == StringExtension.ToInt32(request.EngagedParty.PartyOrPartyRole.Id))
                        ?? throw new Exception("Party:008:Individual not found");

                    partyRoleDto.IndividualId = individual.Id;
                    partyRoleDto.PartyId = individual.PartyId;
                }
                else if (request.EngagedParty.PartyOrPartyRole.ReferredType == "Organization")
                {
                    var organization = await _organizationService.FindOneAsync(x => x.Id == StringExtension.ToInt32(request.EngagedParty.PartyOrPartyRole.Id))
                        ?? throw new Exception("Party:001:Organization not found");

                    partyRoleDto.OrganizationId = organization.Id;
                    partyRoleDto.PartyId = organization.PartyId;
                }

                // 3. PartyRole kaydet (ID oluşsun)
                partyRoleDto.Id = await AddAsync(partyRoleDto.ToEntity());

                var allContactMediums = new List<ContactMediumDto>();
                if (request.ContactMedium != null)
                    allContactMediums.AddRange((IEnumerable<ContactMediumDto>)request.ContactMedium);
                
                foreach (var cm in allContactMediums)
                {
                    await _contactMediumService.UpsertContactMediumAsync(
                        partyId: partyRoleDto.PartyId,
                        medium: cm,
                        isFromCredential: false);
                }

                await _unitOfWork.SaveChangesAsync();
                await transaction.CommitAsync();

                return partyRoleDto;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}