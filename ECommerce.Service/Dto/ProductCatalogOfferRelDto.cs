using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class ProductCatalogOfferRelDto : DtoBase
    {
        public ProductCatalogOfferRelDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int ProductCatalogId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int OfferId { get; set; }

        public int Priority { get; set; }

        public DateOnly ValidFrom { get; set; }

        public DateOnly ValidThru { get; set; }

        public int StId { get; set; }

        public int LogicalDeleteKey { get; set; }
    }

    public static class ProductCatalogOfferRelExtensions
    {
        public static ProductCatalogOfferRel ToEntity(this ProductCatalogOfferRelDto obj)
        {
            return ECommerceMapper.Mapper.Map<ProductCatalogOfferRelDto, ProductCatalogOfferRel>(obj);
        }

        public static ProductCatalogOfferRelDto ToDto(this ProductCatalogOfferRel obj)
        {
            return ECommerceMapper.Mapper.Map<ProductCatalogOfferRel, ProductCatalogOfferRelDto>(obj);
        }

        public static IEnumerable<ProductCatalogOfferRel> ToEntityList(this IEnumerable<ProductCatalogOfferRelDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<ProductCatalogOfferRelDto>, IEnumerable<ProductCatalogOfferRel>>(obj);
        }

        public static IEnumerable<ProductCatalogOfferRelDto> ToDtoList(this IEnumerable<ProductCatalogOfferRel> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<ProductCatalogOfferRel>, IEnumerable<ProductCatalogOfferRelDto>>(obj);
        }

        public static Task<IEnumerable<ProductCatalogOfferRel>> ToEntityListAsync(
            this Task<IEnumerable<ProductCatalogOfferRelDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<ProductCatalogOfferRelDto>, IEnumerable<ProductCatalogOfferRel>>(obj);
        }

        public static Task<IEnumerable<ProductCatalogOfferRelDto>> ToDtoListAsync(
            this Task<IEnumerable<ProductCatalogOfferRel>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<ProductCatalogOfferRel>, IEnumerable<ProductCatalogOfferRelDto>>(obj);
        }

        public static Task<ProductCatalogOfferRel> ToEntityAsync(this Task<ProductCatalogOfferRelDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<ProductCatalogOfferRelDto, ProductCatalogOfferRel>(obj);
        }

        public static Task<ProductCatalogOfferRelDto> ToDtoAsync(this Task<ProductCatalogOfferRel> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<ProductCatalogOfferRel, ProductCatalogOfferRelDto>(obj);
        }
    }
}