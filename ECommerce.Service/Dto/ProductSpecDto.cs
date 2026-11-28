using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class ProductSpecDto : DtoBase
    {
        public ProductSpecDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int OrganizationId { get; set; }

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

    }

    public static class ProductSpecExtensions
    {
        public static ProductSpec ToEntity(this ProductSpecDto obj)
        {
            return ECommerceMapper.Mapper.Map<ProductSpecDto, ProductSpec>(obj);
        }

        public static ProductSpecDto ToDto(this ProductSpec obj)
        {
            return ECommerceMapper.Mapper.Map<ProductSpec, ProductSpecDto>(obj);
        }

        public static IEnumerable<ProductSpec> ToEntityList(this IEnumerable<ProductSpecDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<ProductSpecDto>, IEnumerable<ProductSpec>>(obj);
        }

        public static IEnumerable<ProductSpecDto> ToDtoList(this IEnumerable<ProductSpec> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<ProductSpec>, IEnumerable<ProductSpecDto>>(obj);
        }

        public static Task<IEnumerable<ProductSpec>> ToEntityListAsync(
            this Task<IEnumerable<ProductSpecDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<ProductSpecDto>, IEnumerable<ProductSpec>>(obj);
        }

        public static Task<IEnumerable<ProductSpecDto>> ToDtoListAsync(
            this Task<IEnumerable<ProductSpec>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<ProductSpec>, IEnumerable<ProductSpecDto>>(obj);
        }

        public static Task<ProductSpec> ToEntityAsync(this Task<ProductSpecDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<ProductSpecDto, ProductSpec>(obj);
        }

        public static Task<ProductSpecDto> ToDtoAsync(this Task<ProductSpec> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<ProductSpec, ProductSpecDto>(obj);
        }
    }
}