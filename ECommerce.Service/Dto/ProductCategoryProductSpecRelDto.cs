using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class ProductCategoryProductSpecRelDto : DtoBase
    {
        public ProductCategoryProductSpecRelDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int ProductCategoryId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int ProductSpecId { get; set; }

        public int Priority { get; set; }
        
        public int IsDefault { get; set; }

        public int StId { get; set; }

        public int LogicalDeleteKey { get; set; }
    }

    public static class ProductCategoryProductSpecRelExtensions
    {
        public static ProductCategoryProductSpecRel ToEntity(this ProductCategoryProductSpecRelDto obj)
        {
            return ECommerceMapper.Mapper.Map<ProductCategoryProductSpecRelDto, ProductCategoryProductSpecRel>(obj);
        }

        public static ProductCategoryProductSpecRelDto ToDto(this ProductCategoryProductSpecRel obj)
        {
            return ECommerceMapper.Mapper.Map<ProductCategoryProductSpecRel, ProductCategoryProductSpecRelDto>(obj);
        }

        public static IEnumerable<ProductCategoryProductSpecRel> ToEntityList(this IEnumerable<ProductCategoryProductSpecRelDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<ProductCategoryProductSpecRelDto>, IEnumerable<ProductCategoryProductSpecRel>>(obj);
        }

        public static IEnumerable<ProductCategoryProductSpecRelDto> ToDtoList(this IEnumerable<ProductCategoryProductSpecRel> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<ProductCategoryProductSpecRel>, IEnumerable<ProductCategoryProductSpecRelDto>>(obj);
        }

        public static Task<IEnumerable<ProductCategoryProductSpecRel>> ToEntityListAsync(
            this Task<IEnumerable<ProductCategoryProductSpecRelDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<ProductCategoryProductSpecRelDto>, IEnumerable<ProductCategoryProductSpecRel>>(obj);
        }

        public static Task<IEnumerable<ProductCategoryProductSpecRelDto>> ToDtoListAsync(
            this Task<IEnumerable<ProductCategoryProductSpecRel>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<ProductCategoryProductSpecRel>, IEnumerable<ProductCategoryProductSpecRelDto>>(obj);
        }

        public static Task<ProductCategoryProductSpecRel> ToEntityAsync(this Task<ProductCategoryProductSpecRelDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<ProductCategoryProductSpecRelDto, ProductCategoryProductSpecRel>(obj);
        }

        public static Task<ProductCategoryProductSpecRelDto> ToDtoAsync(this Task<ProductCategoryProductSpecRel> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<ProductCategoryProductSpecRel, ProductCategoryProductSpecRelDto>(obj);
        }
    }
}