using System.ComponentModel.DataAnnotations;
using ECommerce.Api.Models.TMFOpenApi5;
using ECommerce.Service.Dto;

namespace ECommerce.Api.Models
{
    public class OrganizationWithIndividualModel
    {
        public OrganizationWithIndividualModel()
        {

        }

        public OrganizationWithIndividualModel(OrganizationModel _organizationModel, IndividualModel _individualModel)
        {
            OrganizationPartyId = _organizationModel.PartyId;
            OrganizationName = _organizationModel.Name;
            OrganizationTaxOffice = _organizationModel.TaxOffice;
            OrganizationTaxNumber = _organizationModel.TaxNumber;
            OrganizationIdentityNumber = _organizationModel.IdentityNumber;
            OrganizationTradeName = _organizationModel.TradeName;
            OrganizationTradeRegisterNumber = _organizationModel.TradeRegisterNumber;
            OrganizationMersisNo = _organizationModel.MersisNo;
            IndividualName = _individualModel.GivenName;
            IndividualLastName = _individualModel.FamilyName;
        }
        public OrganizationWithIndividualModel(OrganizationDto organizationDto, IndividualDto individualDto)
        {
            OrganizationPartyId = organizationDto.PartyId;
            OrganizationName = organizationDto.Name;
            OrganizationTaxOffice = organizationDto.TaxOffice;
            OrganizationTaxNumber = organizationDto.TaxNumber;
            OrganizationIdentityNumber = organizationDto.IdentityNumber;
            OrganizationTradeName = organizationDto.TradeName;
            OrganizationTradeRegisterNumber = organizationDto.TradeRegisterNumber;
            OrganizationMersisNo = organizationDto.MersisNo;
            IndividualName = individualDto.Name;
            IndividualLastName = individualDto.LastName;
        }

        public int OrganizationPartyId { get; set; }
        [MaxLength(250)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string OrganizationName { get; set; }
        [MaxLength(250)]
        public string? OrganizationTaxOffice { get; set; }
        public long OrganizationTaxNumber { get; set; }
        public long OrganizationIdentityNumber { get; set; }
        [MaxLength(50)]
        public string? OrganizationTradeName { get; set; }
        public long OrganizationTradeRegisterNumber { get; set; }
        public long OrganizationMersisNo { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string IndividualName { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string IndividualLastName { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string IndividualEMail { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string IndividualPassword { get; set; }

        public OrganizationDto CopyToOrganizationDto(PartyDto partyDto)
        {
            OrganizationDto entityDto = new OrganizationDto();
            entityDto.PartyId = partyDto.Id;
            entityDto.Name = OrganizationName;
            entityDto.TaxOffice = OrganizationTaxOffice;
            entityDto.TaxNumber = OrganizationTaxNumber;
            entityDto.IdentityNumber = OrganizationIdentityNumber;
            entityDto.TradeName = OrganizationTradeName;
            entityDto.TradeRegisterNumber = OrganizationTradeRegisterNumber;
            entityDto.MersisNo = OrganizationMersisNo;
            return entityDto;
        }

        public IndividualDto CopyToIndividualDto(PartyDto partyDto)
        {
            IndividualDto entityDto = new IndividualDto();
            entityDto.PartyId = partyDto.Id;
            entityDto.Name = IndividualName;
            entityDto.LastName = IndividualLastName;
            return entityDto;
        }

        public ApplicationUserDto CopyToApplicationUserDto(int organizationId, int partyRoleId)
        {
            ApplicationUserDto entityDto = new ApplicationUserDto();
            entityDto.OrganizationId = organizationId;
            entityDto.PartyRoleId = partyRoleId;
            entityDto.EMail = IndividualEMail;
            entityDto.Password = IndividualPassword;
            return entityDto;
        }
    }
}