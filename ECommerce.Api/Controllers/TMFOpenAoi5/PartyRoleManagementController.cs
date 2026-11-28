using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ECommerce.Core.Controller;
using ECommerce.Service.Contracts;
using ECommerce.Service.Dto.Request;
using ECommerce.Api.Models.TMFOpenApi5;


namespace ECommerce.Api.Controllers.TMFOpenApi5
{
    [Authorize]
    [Route("api/v5/partyRoleManagement")]
    [ApiController]
    public class PartyRoleManagementController : ECommerceControllerBase
    {
        int _organizationId;

        IMapper _mapper;
        IPartyService _partyService;
        IIndividualService _individualService;
        IOrganizationService _organizationService;
        IPartyRoleService _partyRoleService;
        IPartyRoleTypeService _partyRoleTypeService;
        IPartyRoleAccountService _partyRoleAccountService;
        IApplicationUserService _applicationUserService;
        IContactMediumService _contactMediumService;
        IPermissionService _permissionService;
        ILocalizationService _localizationService;
        ILocalizableFieldsService _localizableFieldsService;
        IOrganizationLanguageRelService _organizationLanguageRelService;
        IProductCatalogService _productCatalogService;
        IOfferService _offerService;
        IAddressService _addressService;

        public PartyRoleManagementController(
            IMapper mapper, 
            ITenantService tenantService, IPartyService partyService, IIndividualService individualService, IOrganizationService organizationService,
            IPartyRoleService partyRoleService, IPartyRoleTypeService partyRoleTypeService, IPartyRoleAccountService partyRoleAccountService,
            IContactMediumService contactMediumService, IApplicationUserService applicationUserService,
            IPermissionService permissionService, ILocalizationService localizationService, ILocalizableFieldsService localizableFieldsService,
            IOrganizationLanguageRelService organizationLanguageRelService, IProductCatalogService productCatalogService,
            IOfferService offerService, IAddressService addressService
        )
        {
            _mapper = mapper;
            _organizationId = tenantService.OrganizationId;

            _partyService = partyService;
            _individualService = individualService;
            _organizationService = organizationService;
            _partyRoleService = partyRoleService;
            _partyRoleTypeService = partyRoleTypeService;
            _partyRoleAccountService = partyRoleAccountService;
            _applicationUserService = applicationUserService;
            _contactMediumService = contactMediumService;
            _permissionService = permissionService;
            _localizationService = localizationService;
            _localizableFieldsService = localizableFieldsService;
            _organizationLanguageRelService = organizationLanguageRelService;
            _productCatalogService = productCatalogService;
            _offerService = offerService;
            _addressService = addressService;
        }

        [HttpPost("PartyRole")]
        [AllowAnonymous]
        public async Task<IActionResult> PartyRole([FromBody] PartyRoleModel partyRoleModel)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var request = _mapper.Map<CreatePartyRoleRequest>(partyRoleModel);

            var result = await _partyRoleService.CreatePartyRoleWithContactMediumsAsync(request, _organizationId);

            return Ok(result);
        }

    }
}