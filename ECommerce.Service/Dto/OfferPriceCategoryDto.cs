using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class OfferPriceCategoryDto : DtoBase
    {
        public OfferPriceCategoryDto()
        {

        }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Name { get; set; }

        [MaxLength(520)]
        public string? Description { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string OfferPriceCategoryCd { get; set; }

    }

    public static class OfferPriceCategoryExtensions
    {
        public static OfferPriceCategory ToEntity(this OfferPriceCategoryDto obj)
        {
            return ECommerceMapper.Mapper.Map<OfferPriceCategoryDto, OfferPriceCategory>(obj);
        }

        public static OfferPriceCategoryDto ToDto(this OfferPriceCategory obj)
        {
            return ECommerceMapper.Mapper.Map<OfferPriceCategory, OfferPriceCategoryDto>(obj);
        }

        public static IEnumerable<OfferPriceCategory> ToEntityList(this IEnumerable<OfferPriceCategoryDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<OfferPriceCategoryDto>, IEnumerable<OfferPriceCategory>>(obj);
        }

        public static IEnumerable<OfferPriceCategoryDto> ToDtoList(this IEnumerable<OfferPriceCategory> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<OfferPriceCategory>, IEnumerable<OfferPriceCategoryDto>>(obj);
        }

        public static Task<IEnumerable<OfferPriceCategory>> ToEntityListAsync(
            this Task<IEnumerable<OfferPriceCategoryDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<OfferPriceCategoryDto>, IEnumerable<OfferPriceCategory>>(obj);
        }

        public static Task<IEnumerable<OfferPriceCategoryDto>> ToDtoListAsync(
            this Task<IEnumerable<OfferPriceCategory>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<OfferPriceCategory>, IEnumerable<OfferPriceCategoryDto>>(obj);
        }

        public static Task<OfferPriceCategory> ToEntityAsync(this Task<OfferPriceCategoryDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<OfferPriceCategoryDto, OfferPriceCategory>(obj);
        }

        public static Task<OfferPriceCategoryDto> ToDtoAsync(this Task<OfferPriceCategory> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<OfferPriceCategory, OfferPriceCategoryDto>(obj);
        }
    }
}