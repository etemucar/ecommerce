using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ECommerce.Core.Controller;
using ECommerce.Service.Contracts;
using ECommerce.Service.Dto;
using ECommerce.Core.Converter;
using ECommerce.Api.Models;
using System.Net;
using ECommerce.Api.Models.TMFOpenApi5;

namespace ECommerce.Api.Controllers.TMFOpenApi5
{
    [Authorize]
    [Route("api/v5/partyManaement")]
    [ApiController]
    public class PartyManagementController : ECommerceControllerBase
    {
        int _organizationPartyId, _organizationId;

        IPartyService _partyService;
        IIndividualService _individualService;
        IOrganizationService _organizationService;
        IPartyRoleService _partyRoleService;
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

        public PartyManagementController(
            ITenantService tenantService, IPartyService partyService, IIndividualService individualService, IOrganizationService organizationService,
            IPartyRoleService partyRoleService, IPartyRoleAccountService partyRoleAccountService,
            IContactMediumService contactMediumService, IApplicationUserService applicationUserService,
            IPermissionService permissionService, ILocalizationService localizationService, ILocalizableFieldsService localizableFieldsService,
            IOrganizationLanguageRelService organizationLanguageRelService, IProductCatalogService productCatalogService,
            IOfferService offerService, IAddressService addressService
        )
        {
            _organizationPartyId = tenantService.PartyId;
            _organizationId = tenantService.OrganizationId;

            _partyService = partyService;
            _individualService = individualService;
            _organizationService = organizationService;
            _partyRoleService = partyRoleService;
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

/*
        [HttpPost("NewOrganization")]
        [AllowAnonymous]
        public async Task<IActionResult> NewOrganization(OrganizationModel organizationModel)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var result = await _organizationService.FindOneAsync(x => x.TaxNumber == organizationModel.TaxNumber);
            if (result != null)
                throw new Exception("Party:001:Organization exists");

            PartyDto partyDto = new PartyDto();
            partyDto.Id = _partyService.Add(partyDto.ToEntity());

            OrganizationDto organizationDto = organizationModel.CopyToOrganizationDto(partyDto);
            organizationDto.Id = _organizationService.Add(organizationDto.ToEntity());

            PartyRoleDto partyRoleDto = new PartyRoleDto(organizationDto, 3);
            partyRoleDto.Id = _partyRoleService.Add(partyRoleDto.ToEntity());

            Utilities.AddLanguageToOrganization(_organizationLanguageRelService, organizationDto.Id, Request.Headers["Accept-Language"].ToString());
            Utilities.CreateOrganizationShop(_localizationService, _localizableFieldsService, _productCatalogService, _offerService, organizationDto.Id, Request.Headers["Accept-Language"].ToString());

            return Ok(organizationModel);
        }

        [HttpPost("NewOrganizationWithUser")]
        [AllowAnonymous]
        public async Task<IActionResult> NewOrganizationWithUser(OrganizationWithIndividualModel organizationWithIndividualModel)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var org = await _organizationService.FindOneAsync(x => x.TaxNumber == organizationWithIndividualModel.OrganizationTaxNumber);
            if (org != null)
                throw new Exception("Party:001:Organization exists");

            PartyDto orgPartyDto = new PartyDto();
            orgPartyDto.Id = _partyService.Add(orgPartyDto.ToEntity());

            OrganizationDto organizationDto = organizationWithIndividualModel.CopyToOrganizationDto(orgPartyDto);
            organizationDto.Id = _organizationService.Add(organizationDto.ToEntity());

            Utilities.AddLanguageToOrganization(_organizationLanguageRelService, organizationDto.Id, Request.Headers["Accept-Language"].ToString());
            Utilities.CreateOrganizationShop(_localizationService, _localizableFieldsService, _productCatalogService, _offerService, organizationDto.Id, Request.Headers["Accept-Language"].ToString());

            var indv = await _applicationUserService.FindOneAsync(x => x.EMail == organizationWithIndividualModel.IndividualEMail);
            if (indv != null)
                throw new Exception("Party:003:User exists");

            PartyDto indvPartyDto = new PartyDto();
            indvPartyDto.ParentId = orgPartyDto.Id;
            indvPartyDto.Id = _partyService.Add(indvPartyDto.ToEntity());

            IndividualDto individualDto = organizationWithIndividualModel.CopyToIndividualDto(indvPartyDto);
            individualDto.Id = _individualService.Add(individualDto.ToEntity());

            PartyRoleDto indvPartyRoleDto = new PartyRoleDto(individualDto, 2);
            indvPartyRoleDto.Id = _partyRoleService.Add(indvPartyRoleDto.ToEntity());

            ApplicationUserDto applicationUserDto = organizationWithIndividualModel.CopyToApplicationUserDto(organizationDto.Id, indvPartyRoleDto.Id);
            await _applicationUserService.AddAsync(applicationUserDto.ToEntity());

            return Ok(organizationWithIndividualModel);
        }

        [HttpPost("NewUser")]
        [AllowAnonymous]
        public async Task<IActionResult> NewUser(IndividualModel individualModel)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var result = await _applicationUserService.FindOneAsync(x => x.EMail == individualModel.EMail);
            if (result != null)
                throw new Exception("Party:003:User exists");

            if (individualModel.ParentPartyId != 0)
            {
                var prntParty = await _partyService.FindOneAsync(x => x.Id == individualModel.ParentPartyId);
                if (prntParty == null)
                    throw new Exception("Party:002:Parent party not found");
            }

            PartyDto partyDto = new PartyDto();
            partyDto.ParentId = individualModel.ParentPartyId;
            partyDto.Id = _partyService.Add(partyDto.ToEntity());

            IndividualDto individualDto = individualModel.CopyToIndividualDto(partyDto);
            individualDto.Id = _individualService.Add(individualDto.ToEntity());

            PartyRoleDto partyRoleDto = new PartyRoleDto(individualDto, 3);
            partyRoleDto.Id = _partyRoleService.Add(partyRoleDto.ToEntity());

            ApplicationUserDto applicationUserDto = individualModel.CopyToApplicationUserDto(partyRoleDto);
            await _applicationUserService.AddAsync(applicationUserDto.ToEntity());

            return Ok(individualDto);
        }


        [HttpPost("NewIndividual")]
        [AllowAnonymous]
        public async Task<IActionResult> NewIndividual(IndividualModel individualModel)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            if (individualModel.ParentPartyId != 0)
            {
                var prntParty = await _partyService.FindOneAsync(x => x.Id == individualModel.ParentPartyId);
                if (prntParty == null)
                    throw new Exception("Party:002:Parent party not found");
            }

            PartyDto partyDto = new PartyDto();
            IndividualDto individualDto = individualModel.CopyToIndividualDto(partyDto);

            ApplicationUser applicationUser = await _applicationUserService.FindOneAsync(x => x.EMail == individualModel.EMail, include: i => i.Include(p => p.PartyRole));
            if (applicationUser == null)
            {
                partyDto.ParentId = individualModel.ParentPartyId;
                partyDto.Id = _partyService.Add(partyDto.ToEntity());
                individualDto.Id = _individualService.Add(individualDto.ToEntity());
            }
            else
            {
                partyDto = _partyService.FindOne(x => x.Id == applicationUser.PartyRole.PartyId).ToDto();
                individualDto = _individualService.FindOne(x => x.Id == applicationUser.PartyRole.IndividualId).ToDto();
            }

            PartyRoleDto partyRoleDto = new PartyRoleDto(individualDto, 4);
            partyRoleDto.Id = _partyRoleService.Add(partyRoleDto.ToEntity());

            return Ok(individualDto);
        }
*/

        [HttpPost("Individual")]
        [AllowAnonymous]
        public async Task<IActionResult> Individual(IndividualModel individualModel)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            PartyDto partyDto = new PartyDto();
            partyDto.Id = _partyService.Add(partyDto.ToEntity());
            partyDto.ParentId = _organizationPartyId;
            IndividualDto individualDto = individualModel.CopyToIndividualDto(partyDto);
            individualDto.Id = _individualService.Add(individualDto.ToEntity());

            return Ok(individualDto);
        }


        [HttpPost("NewPermission")]
        public async Task<IActionResult> NewPermission(PermissionModel permissionModel)
        {
            if (!ModelState.IsValid)
                throw new Exception("ApplicationUsername and password must be entered");

            PermissionDto permissionDto = permissionModel.CopyToPermissionDto();
            await _permissionService.AddAsync(permissionDto.ToEntity());

            return Ok(permissionModel);
        }

        [HttpPost("NewPartyRoleAccount")]
        public async Task<IActionResult> NewPartyRoleAccount(PartyRoleAccountDto partyRoleAccountDto)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            await _partyRoleAccountService.AddAsync(partyRoleAccountDto.ToEntity());

            return Ok(partyRoleAccountDto);
        }


        [AllowAnonymous]
        [HttpGet("ResolveOrganizationId/{storeName}")]
        [ProducesResponseType(typeof(int), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> ResolveOrganizationId(string storeName)
        {
            var organizationDto = await _organizationService.FindOneAsync(o => o.Name == storeName);

            if (organizationDto == null)
            {
                return NotFound(new { message = $"Party-004:Organization bot exists." });
            }

            return Ok(organizationDto.Id);
        }







        /*
                        [HttpGet("Organization/{id}")]
                        public async Task<ActionResult> Organization(int id)
                        {
                            var Organization = await _organizationService.FindOneAsync(x => x.Id == id);

                            if (Organization == null)
                            {
                                return NoContent();
                            }
                            else
                            {
                                var participants = await _participantService.FindAsync(x => x.OrganizationId == id, o => o.OrderByDescending(r => r.Id));
                                if (participants != null)
                                    Organization.Participants = (ICollection<Participant>)participants;
                            }            

                            return Ok(Organization.ToDto());
                        }        

                        [HttpPost("AddParticipantToOrganization")]
                        [AllowAnonymous]
                        public async Task<IActionResult> AddParticipantToOrganization(ParticipantDto participantDto)
                        {
                            if (!ModelState.IsValid)
                                return ValidationProblem(ModelState);

                            var user = await _userService.FindOneAsync(x => x.Id == participantDto.UserId);

                            if (user == null)
                               return ValidationProblem($"Kullanıcı yok, {participantDto.UserId}");  

                            var organization = await _organizationService.FindOneAsync(x => x.Id == participantDto.OrganizationId);

                            if (organization == null)
                               return ValidationProblem($"Organizasyon yok, {participantDto.OrganizationId}");  

                            await _participantService.AddAsync(participantDto.ToEntity());

                            return Ok(participantDto);
                        }

                        [HttpPost("AddTimeSchedule")]
                        [AllowAnonymous]
                        public async Task<IActionResult> AddTimeSchedule(TimeScheduleDto tsDto)
                        {
                            if (!ModelState.IsValid)
                                return ValidationProblem(ModelState);

                            var organization = await _organizationService.FindOneAsync(x => x.Id == tsDto.OrganizationId);

                            if (organization == null)
                               return ValidationProblem($"Organizasyon yok, {tsDto.OrganizationId}");  

                            var ts = await _timeScheduleService.FindOneAsync(x => x.OrganizationId == tsDto.OrganizationId);
                            if (ts != null) {
                                tsDto.Id = ts.Id;
                                await _timeScheduleService.AddOrUpdateAsync(tsDto.ToEntity());
                            }
                            else {
                                await _timeScheduleService.AddAsync(tsDto.ToEntity());                
                            }



                            return Ok(tsDto);
                        }



                        [HttpPatch("Uye/{id}")]
                        public async Task<ActionResult> UyeGuncelle(int id, JsonPatchDocument<UyeModelDto> patchDoc)
                        {

                            if (patchDoc == null)
                            {
                                return NotFound();
                            }

                            var uye = await _kullaniciService.FindOneAsync(x => x.Id == id);

                            if (uye == null)
                            {
                                return NotFound();
                            }     

                            UyeModelDto uyeModelDto = uye.ToUyeModel();

                            patchDoc.ApplyTo(uyeModelDto, ModelState);

                            if (uye.Telefonu != uyeModelDto.Telefonu)
                            {
                               ModelState.AddModelError(nameof(uye.Telefonu), "Cep telefonu bilgisini değiştiremezsiniz");
                               return ValidationProblem(ModelState);
                            }

                            if (!TryValidateModel(uyeModelDto))
                            {
                                return ValidationProblem(ModelState);
                            }

                            uye.CopyFrom(uyeModelDto.ToEntity());

                            await _kullaniciService.AddOrUpdateAsync(uye);

                            return Ok(uyeModelDto);
                        }        

                        private List<SabitTanimDetay>OzellikDegerleriAl(SabitTanim st)
                        {
                            IEnumerable<SabitTanimDetay> std = null;
                            if (st != null)
                            {
                                std = _sabitTanimDetayService.Find(x => x.SabitTanimId == st.Id, o => o.OrderByDescending(r => r.Id));
                                foreach (var item in std)
                                {
                                    IEnumerable<SabitTanimDetayDeger> stdd = _sabitTanimDetayDegerService.Find(x => x.SabitTanimDetayId == item.Id);
                                    if (stdd != null)
                                        item.SabitTanimDetayDegerleri = (ICollection<SabitTanimDetayDeger>)stdd;
                                }

                                //if (std != null)
                                //    uyeDto.SabitTanimDetaylar = (IList<SabitTanimDetayDto>)std;
                            }
                            List<SabitTanimDetay> stdList = new List<SabitTanimDetay>();
                            if (std != null)
                                stdList = std.ToList();

                            return stdList;
                        }

                        [HttpGet("UyeOzellik/{id}")]
                        public async Task<ActionResult> UyeOzellik(int id)
                        {

                            var st = _sabitTanimService.FindOne(x => x.Adi == "OZELLIKLER");
                            List<SabitTanimDetay> ozellik = OzellikDegerleriAl(st);

                            IEnumerable<KullaniciOzellik> oList = null;
                            oList = (await _kullaniciOzellikService.FindAsync(x => x.KullaniciId == id, o => o.OrderByDescending(r => r.Id))).Where(x => ozellik.Any(o => o.Id == x.SabitTanimDetayId)).ToList();

                            if (oList == null)
                            {
                                return NoContent();
                            }

                            return Ok(oList);
                        }

                        [HttpPatch("UyeOzellik/{uyeId}/{uyeOzellikId}")]                       
                        public async Task<ActionResult> UyeOzellikGuncelle(int uyeId, int uyeOzellikId, JsonPatchDocument<KullaniciOzellikDto> patchDoc)
                        {

                            if (patchDoc == null)
                            {
                                return NotFound();
                            }

                            var uye = await _kullaniciService.FindOneAsync(x => x.Id == uyeId);
                            if (uye == null)
                            {
                                return NotFound();
                            }     


                            var uyeOzellik  = await _kullaniciOzellikService.FindOneAsync(x => x.KullaniciId == uye.Id && x.SabitTanimDetayId == uyeOzellikId);
                            if (uyeOzellik == null)
                            {
                                SabitTanimDetay ozellik = await _sabitTanimDetayService.FindOneAsync(x => x.Id == uyeOzellikId);
                                if (ozellik == null)
                                {
                                    return NoContent();
                                }
                                else
                                {
                                    uyeOzellik = new KullaniciOzellik();
                                    uyeOzellik.KullaniciId = uye.Id;                            
                                    uyeOzellik.SabitTanimDetayId = uyeOzellikId;
                                }
                            }

                            KullaniciOzellikDto uyeOzellikDto = uyeOzellik.ToDto();

                            patchDoc.ApplyTo(uyeOzellikDto, ModelState);

                            if (!TryValidateModel(uyeOzellikDto))
                            {
                                return ValidationProblem(ModelState);
                            }
                            if(uye.Id != uyeOzellikDto.KullaniciId)
                            {
                                return ValidationProblem(nameof(uye.Id), "Kullanıcı bilgisini değiştiremezsiniz");
                            }

                            SabitTanimDetayDeger ozellikDegeri = await _sabitTanimDetayDegerService.FindOneAsync(x => x.SabitTanimDetayId == uyeOzellikId && x.Id == uyeOzellikDto.SabitTanimDetayDegerId);
                            if (ozellikDegeri == null)
                            {
                                return NoContent();
                            }

                            await _kullaniciOzellikService.AddOrUpdateAsync(uyeOzellikDto.ToEntity());

                            return await UyeOzellik(uyeId);

                        }

                        [HttpGet("UyeBolge/{id}")]
                        public async Task<ActionResult> UyeBolge(int id)
                        {

                            var st = _sabitTanimService.FindOne(x => x.Adi == "BOLGELER");
                            List<SabitTanimDetay> ozellik = OzellikDegerleriAl(st);

                            IEnumerable<KullaniciOzellik> oList = null;
                            oList = (await _kullaniciOzellikService.FindAsync(x => x.KullaniciId == id, o => o.OrderByDescending(r => r.Id))).Where(x => ozellik.Any(o => o.Id == x.SabitTanimDetayId)).ToList();

                            if (oList == null)
                            {
                                return NoContent();
                            }

                            return Ok(oList);
                        }

                        [HttpPatch("UyeBolge/{uyeId}/{uyeBolgeId}")]                       
                        public async Task<ActionResult> UyeBolgeGuncelle(int uyeId, int uyeBolgeId, JsonPatchDocument<KullaniciOzellikDto> patchDoc)
                        {

                            if (patchDoc == null)
                            {
                                return NotFound();
                            }

                            var uye = await _kullaniciService.FindOneAsync(x => x.Id == uyeId);
                            if (uye == null)
                            {
                                return NotFound();
                            }     


                            var uyeOzellik  = await _kullaniciOzellikService.FindOneAsync(x => x.KullaniciId == uye.Id && x.SabitTanimDetayId == uyeBolgeId);
                            if (uyeOzellik == null)
                            {
                                SabitTanimDetay ozellik = await _sabitTanimDetayService.FindOneAsync(x => x.Id == uyeBolgeId);
                                if (ozellik == null)
                                {
                                    return NoContent();
                                }
                                else
                                {
                                    uyeOzellik = new KullaniciOzellik();
                                    uyeOzellik.KullaniciId = uye.Id;                            
                                    uyeOzellik.SabitTanimDetayId = uyeBolgeId;
                                }
                            }

                            KullaniciOzellikDto uyeOzellikDto = uyeOzellik.ToDto();

                            patchDoc.ApplyTo(uyeOzellikDto, ModelState);

                            if (!TryValidateModel(uyeOzellikDto))
                            {
                                return ValidationProblem(ModelState);
                            }
                            if(uye.Id != uyeOzellikDto.KullaniciId)
                            {
                                return ValidationProblem(nameof(uye.Id), "Kullanıcı bilgisini değiştiremezsiniz");
                            }

                            SabitTanimDetayDeger ozellikDegeri = await _sabitTanimDetayDegerService.FindOneAsync(x => x.SabitTanimDetayId == uyeBolgeId && x.Id == uyeOzellikDto.SabitTanimDetayDegerId);
                            if (ozellikDegeri == null)
                            {
                                return NoContent();
                            }

                            await _kullaniciOzellikService.AddOrUpdateAsync(uyeOzellikDto.ToEntity());

                            return await UyeOzellik(uyeId);

                        }

                        [HttpGet("UyeFoto/{id}")]
                        public async Task<ActionResult> UyeFoto(int id)
                        {
                            KullaniciFoto klncF = new KullaniciFoto();
                            IEnumerable<KullaniciFoto> oList = null;
                            klncF.KullaniciId = id;
                            oList = await _kullaniciFotoService.FindAsync(x => x.KullaniciId == id, o => o.OrderByDescending(r => r.Id));
                            if (oList == null)
                            {
                                return NoContent();
                            }

                            return Ok(oList);
                        }   

                        [HttpPost("UyeFotoGuncelle")]
                        public async Task<ActionResult> UyeFotoGuncelle(int uyeId, int uyeFotoId, JsonPatchDocument<KullaniciFotoDto> patchDoc)
                        {
                            if (patchDoc == null)
                            {
                                return NotFound();
                            }

                            var uye = await _kullaniciService.FindOneAsync(x => x.Id == uyeId);
                            if (uye == null)
                            {
                                return NotFound();
                            }     


                            var uyeFoto  = await _kullaniciFotoService.FindOneAsync(x => x.KullaniciId == uye.Id && x.Id == uyeFotoId);
                            if (uyeFoto == null)
                            {
                                uyeFoto = new KullaniciFoto();
                                uyeFoto.KullaniciId = uye.Id;                            
                            }            

                            KullaniciFotoDto uyeFotoDto = uyeFoto.ToDto();

                            patchDoc.ApplyTo(uyeFotoDto, ModelState);

                            if (!TryValidateModel(uyeFotoDto))
                            {
                                return ValidationProblem(ModelState);
                            }

                            if(uye.Id != uyeFotoDto.Id)
                            {
                                return ValidationProblem(nameof(uye.Id), "Kullanıcı bilgisini değiştiremezsiniz");
                            }

                            await _kullaniciFotoService.AddOrUpdateAsync(uyeFotoDto.ToEntity());

                            return await UyeFoto(uyeId);

                        }

                        [HttpGet("UyeTum/{id}")]
                        public async Task<ActionResult> UyeTum(int id)
                        {
                            var uye = await _kullaniciService.FindOneAsync(x => x.Id == id);

                            if (uye != null)
                            {
                                var uOzl = await _kullaniciOzellikService.FindAsync(x => x.KullaniciId == id, o => o.OrderByDescending(r => r.Id));
                                if (uOzl != null)
                                    uye.Ozellikler = (ICollection<KullaniciOzellik>)uOzl;
                                var uFoto = await _kullaniciFotoService.FindAsync(x => x.KullaniciId == id, o => o.OrderByDescending(r => r.Id));
                                if (uFoto != null)
                                    uye.KullaniciFoto = (ICollection<KullaniciFoto>)uFoto;
                            }

                            //sabitTanimDetayDegerService = sabitTanimDetayDegerService;
                            var uyeDto = uye.ToDto();
                            return Ok(uyeDto);
                        }        
                */

    }
}

