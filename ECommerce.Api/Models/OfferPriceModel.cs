using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Net.Mail;
using ECommerce.Service.Dto;

namespace ECommerce.Api.Models
{
    public class OfferPriceModel
    {
        public OfferPriceModel()
        {
        }

        public OfferPriceModel(OfferPriceDto offerPriceDto, OfferPriceDetailDto offerPriceDetailDto)
        {
            OfferPriceId = offerPriceDto.Id;
            OfferPriceTypeCd = offerPriceDto.OfferPriceTypeCd;
            Name = offerPriceDto.Name;
            Description = offerPriceDto.Description;
            RunFrequency = offerPriceDto.RunFrequency;
            RunFrequencyTypeCd = offerPriceDto.RunFrequencyTypeCd;
            CurrencyCode = offerPriceDto.CurrencyCode;
            Price = offerPriceDetailDto.Price;
            PriceUnitTypeCd = offerPriceDetailDto.PriceUnitTypeCd;
            ValidFrom = offerPriceDetailDto.ValidFrom;
            ValidThru = offerPriceDetailDto.ValidThru;         
            StatusId = offerPriceDto.StatusId;
            IsDeleted = offerPriceDto.IsDeleted;
        }


        public int OfferPriceId { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string OfferPriceTypeCd { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Name { get; set; }

        [MaxLength(250)]
        public string? Description { get; set; }

        public int? RunFrequency { get; set; }

        [MaxLength(50)]
        public string? RunFrequencyTypeCd { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string CurrencyCode { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string PriceUnitTypeCd { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public DateOnly ValidFrom { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public DateOnly ValidThru { get; set; }

        public int StatusId { get; set; }

        public int IsDeleted { get; set; }


        public OfferPriceDto CopyToOfferPriceDto()
        {
            OfferPriceDto entityDto = new OfferPriceDto();
            entityDto.Id = OfferPriceId;
            entityDto.OfferPriceTypeCd = "ONETIME";
            entityDto.Name = Name;
            entityDto.Description = Description;
            entityDto.RunFrequency = RunFrequency;
            entityDto.RunFrequencyTypeCd = RunFrequencyTypeCd;
            entityDto.CurrencyCode = "TRL";
            entityDto.StatusId = StatusId;
            entityDto.IsDeleted = IsDeleted;
            return entityDto;
        }

        public OfferPriceDetailDto CopyToOfferPriceDetailDto()
        {
            OfferPriceDetailDto entityDto = new OfferPriceDetailDto();
            entityDto.Price = Price;
            entityDto.PriceUnitTypeCd = PriceUnitTypeCd;
            entityDto.ValidFrom = ValidFrom;
            entityDto.ValidThru = ValidThru;
            entityDto.StatusId = StatusId;
            entityDto.IsDeleted = IsDeleted;
            return entityDto;
        }


    }
}