using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class ProductCatalogDto : DtoBase
    {
        public ProductCatalogDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int OrganizationId { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string ProductCatalogCd { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Name { get; set; }

        [MaxLength(250)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public DateOnly ValidFrom { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public DateOnly ValidThru { get; set; }        

    }

    public static class ProductCatalogExtensions
    {
        public static ProductCatalog ToEntity(this ProductCatalogDto obj)
        {
            return ECommerceMapper.Mapper.Map<ProductCatalogDto, ProductCatalog>(obj);
        }

        public static ProductCatalogDto ToDto(this ProductCatalog obj)
        {
            return ECommerceMapper.Mapper.Map<ProductCatalog, ProductCatalogDto>(obj);
        }

        public static IEnumerable<ProductCatalog> ToEntityList(this IEnumerable<ProductCatalogDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<ProductCatalogDto>, IEnumerable<ProductCatalog>>(obj);
        }

        public static IEnumerable<ProductCatalogDto> ToDtoList(this IEnumerable<ProductCatalog> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<ProductCatalog>, IEnumerable<ProductCatalogDto>>(obj);
        }

        public static Task<IEnumerable<ProductCatalog>> ToEntityListAsync(
            this Task<IEnumerable<ProductCatalogDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<ProductCatalogDto>, IEnumerable<ProductCatalog>>(obj);
        }

        public static Task<IEnumerable<ProductCatalogDto>> ToDtoListAsync(
            this Task<IEnumerable<ProductCatalog>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<ProductCatalog>, IEnumerable<ProductCatalogDto>>(obj);
        }

        public static Task<ProductCatalog> ToEntityAsync(this Task<ProductCatalogDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<ProductCatalogDto, ProductCatalog>(obj);
        }

        public static Task<ProductCatalogDto> ToDtoAsync(this Task<ProductCatalog> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<ProductCatalog, ProductCatalogDto>(obj);
        }
    }
}