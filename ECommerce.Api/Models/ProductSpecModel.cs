using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Net.Mail;
using ECommerce.Service.Dto;

namespace ECommerce.Api.Models
{
    public class ProductSpecModel
    {
        public ProductSpecModel()
        {
        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int ProductCategoryId { get; set; }
        
        public int IsDefaultCategory { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string ProductSpecCd { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Name { get; set; }

        [MaxLength(250)]
        public string? Description { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string ProductSpecTypeCd { get; set; }

        public int AppliedBillingRateSpecId { get; set; }

        public IList<ProductSpecVolumeDto> ProductSpecVolumes { get; set; }

        public int StatusId { get; set; }

        public int IsDeleted { get; set; }

        public ProductSpecDto CopyToProductSpecDto()
        {
            ProductSpecDto entityDto = new ProductSpecDto();
            entityDto.ProductSpecCd = ProductSpecCd;
            entityDto.Name = Name;
            entityDto.Description = Description;
            entityDto.ProductSpecTypeCd = ProductSpecTypeCd;
            entityDto.AppliedBillingRateSpecId = AppliedBillingRateSpecId;
            entityDto.StatusId = StatusId;
            entityDto.IsDeleted = IsDeleted;
            return entityDto;
        }
    }
}