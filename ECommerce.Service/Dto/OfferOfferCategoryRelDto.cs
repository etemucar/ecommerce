using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class OfferOfferCategoryRelDto : DtoBase
    {
        public OfferOfferCategoryRelDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int OfferId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int OfferCategoryId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int PrimaryFlag { get; set; }

    }

    public static class OfferOfferCategoryRelExtensions
    {
        public static OfferOfferCategoryRel ToEntity(this OfferOfferCategoryRelDto obj)
        {
            return ECommerceMapper.Mapper.Map<OfferOfferCategoryRelDto, OfferOfferCategoryRel>(obj);
        }

        public static OfferOfferCategoryRelDto ToDto(this OfferOfferCategoryRel obj)
        {
            return ECommerceMapper.Mapper.Map<OfferOfferCategoryRel, OfferOfferCategoryRelDto>(obj);
        }

        public static IEnumerable<OfferOfferCategoryRel> ToEntityList(this IEnumerable<OfferOfferCategoryRelDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<OfferOfferCategoryRelDto>, IEnumerable<OfferOfferCategoryRel>>(obj);
        }

        public static IEnumerable<OfferOfferCategoryRelDto> ToDtoList(this IEnumerable<OfferOfferCategoryRel> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<OfferOfferCategoryRel>, IEnumerable<OfferOfferCategoryRelDto>>(obj);
        }

        public static Task<IEnumerable<OfferOfferCategoryRel>> ToEntityListAsync(
            this Task<IEnumerable<OfferOfferCategoryRelDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<OfferOfferCategoryRelDto>, IEnumerable<OfferOfferCategoryRel>>(obj);
        }

        public static Task<IEnumerable<OfferOfferCategoryRelDto>> ToDtoListAsync(
            this Task<IEnumerable<OfferOfferCategoryRel>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<OfferOfferCategoryRel>, IEnumerable<OfferOfferCategoryRelDto>>(obj);
        }

        public static Task<OfferOfferCategoryRel> ToEntityAsync(this Task<OfferOfferCategoryRelDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<OfferOfferCategoryRelDto, OfferOfferCategoryRel>(obj);
        }

        public static Task<OfferOfferCategoryRelDto> ToDtoAsync(this Task<OfferOfferCategoryRel> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<OfferOfferCategoryRel, OfferOfferCategoryRelDto>(obj);
        }
    }
}