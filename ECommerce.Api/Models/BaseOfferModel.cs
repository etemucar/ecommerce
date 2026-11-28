using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Net.Mail;
using ECommerce.Service.Dto;

namespace ECommerce.Api.Models
{
    public class BaseOfferModel
    {
        public BaseOfferModel()
        {
        }

        [MaxLength(250)]
        public string? Description { get; set; }

        public int? ProductSpecId { get; set; }

        public string? OfferCdPrefix { get; set; }

        public string? OfferCdPostfix { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string ContentType { get; set; } //Content / HoeToUse

        public string? Text { get; set; } //Product / Offer / Party

        public IList<int> Medias { get; set; }

        public IList<int> Prices { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public DateOnly ValidFrom { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public DateOnly ValidThru { get; set; }

        public int StatusId { get; set; }

        public int IsDeleted { get; set; }

        public OfferDto CopyToOfferDto()
        {
            OfferDto entityDto = new OfferDto();
            entityDto.OfferCd = "";
            entityDto.Description = Description;
            entityDto.OfferTypeCd = "SIMPLE";
            //entityDto.ValidFrom = DateOnly.FromDateTime(DateTime.Now);
            //entityDto.ValidThru = DateOnly.MaxValue;
            entityDto.ValidFrom = ValidFrom;
            entityDto.ValidThru = ValidThru;
            entityDto.StatusId = StatusId;
            entityDto.IsDeleted = IsDeleted;
            return entityDto;
        }

        public OfferDto CopyToProductDto()
        {
            OfferDto entityDto = new OfferDto();
            entityDto.OfferCd = "";
            entityDto.Description = Description;
            entityDto.OfferTypeCd = "BASE";
            entityDto.ProductSpecId = ProductSpecId;
            entityDto.ValidFrom = ValidFrom;
            entityDto.ValidThru = ValidThru;
            entityDto.StatusId = StatusId;
            entityDto.IsDeleted = IsDeleted;
            return entityDto;
        }

        public ContentDto CopyToContentDto(string lang)
        {
            ContentDto entityDto = new ContentDto();
            entityDto.EntityType = "PRODUCT";
            entityDto.ContentType = ContentType;
            entityDto.Text = Text;
            entityDto.ValidFrom = ValidFrom;
            entityDto.ValidThru = ValidThru;
            entityDto.LanguageCd = lang;
            return entityDto;
        }

    }
}