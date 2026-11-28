using System.ComponentModel.DataAnnotations;
using ECommerce.Service.Dto;

namespace ECommerce.Api.Models
{
    public class OrganizationModel
    {
        public OrganizationModel()
        {
            
        }

        public OrganizationModel(OrganizationDto entityDto)
        {
            PartyId = entityDto.PartyId;
            TaxOffice = entityDto.TaxOffice;
            TaxNumber = entityDto.TaxNumber;
            IdentityNumber = entityDto.IdentityNumber;
            TradeName = entityDto.TradeName;
            TradeRegisterNumber = entityDto.TradeRegisterNumber;
            MersisNo = entityDto.MersisNo;
        }

        public int PartyId { get; set; }
        [MaxLength(250)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Name { get; set; }
        [MaxLength(250)]
        public string? TaxOffice { get; set; }
        public long TaxNumber { get; set; }
        public long IdentityNumber { get; set; }
        [MaxLength(50)]
        public string? TradeName { get; set; }
        public long TradeRegisterNumber { get; set; }
        public long MersisNo { get; set; }
        
        public OrganizationDto CopyToOrganizationDto(PartyDto partyDto)
        {
            OrganizationDto entityDto = new OrganizationDto();
            entityDto.PartyId = partyDto.Id;
            entityDto.Name = Name;
            entityDto.TaxOffice = TaxOffice;
            entityDto.TaxNumber = TaxNumber;
            entityDto.IdentityNumber = IdentityNumber;
            entityDto.TradeName = TradeName;
            entityDto.TradeRegisterNumber = TradeRegisterNumber;
            entityDto.MersisNo = MersisNo;
            return entityDto;
        }    
    }
}