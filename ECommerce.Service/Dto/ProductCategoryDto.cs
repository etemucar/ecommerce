using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class ProductCategoryDto : DtoBase
    {
        public ProductCategoryDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int OrganizationId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int ParentId { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string ProductCategoryCd { get; set; }
        
        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Name { get; set; }

        [MaxLength(250)]
        public string? Description { get; set; }

        public int StId { get; set; }

        public int LogicalDeleteKey { get; set; }
    }

    public static class ProductCategoryExtensions
    {
        public static ProductCategory ToEntity(this ProductCategoryDto obj)
        {
            return ECommerceMapper.Mapper.Map<ProductCategoryDto, ProductCategory>(obj);
        }

        public static ProductCategoryDto ToDto(this ProductCategory obj)
        {
            return ECommerceMapper.Mapper.Map<ProductCategory, ProductCategoryDto>(obj);
        }

        public static IEnumerable<ProductCategory> ToEntityList(this IEnumerable<ProductCategoryDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<ProductCategoryDto>, IEnumerable<ProductCategory>>(obj);
        }

        public static IEnumerable<ProductCategoryDto> ToDtoList(this IEnumerable<ProductCategory> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<ProductCategory>, IEnumerable<ProductCategoryDto>>(obj);
        }

        public static Task<IEnumerable<ProductCategory>> ToEntityListAsync(
            this Task<IEnumerable<ProductCategoryDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<ProductCategoryDto>, IEnumerable<ProductCategory>>(obj);
        }

        public static Task<IEnumerable<ProductCategoryDto>> ToDtoListAsync(
            this Task<IEnumerable<ProductCategory>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<ProductCategory>, IEnumerable<ProductCategoryDto>>(obj);
        }

        public static Task<ProductCategory> ToEntityAsync(this Task<ProductCategoryDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<ProductCategoryDto, ProductCategory>(obj);
        }

        public static Task<ProductCategoryDto> ToDtoAsync(this Task<ProductCategory> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<ProductCategory, ProductCategoryDto>(obj);
        }
    }
}