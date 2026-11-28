using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class OfferOfferPriceRelDto : DtoBase
    {
        public OfferOfferPriceRelDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int OfferFromId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int OfferToId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int OfferPriceId { get; set; }

        [MaxLength(50)]
        public string? OfferPriceCategoryCd { get; set; }

        public int Priority { get; set; }

        public DateOnly ValidFrom { get; set; }

        public DateOnly ValidThru { get; set; }

    }

    public static class OfferOfferPriceRelExtensions
    {
        public static OfferOfferPriceRel ToEntity(this OfferOfferPriceRelDto obj)
        {
            return ECommerceMapper.Mapper.Map<OfferOfferPriceRelDto, OfferOfferPriceRel>(obj);
        }

        public static OfferOfferPriceRelDto ToDto(this OfferOfferPriceRel obj)
        {
            return ECommerceMapper.Mapper.Map<OfferOfferPriceRel, OfferOfferPriceRelDto>(obj);
        }

        public static IEnumerable<OfferOfferPriceRel> ToEntityList(this IEnumerable<OfferOfferPriceRelDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<OfferOfferPriceRelDto>, IEnumerable<OfferOfferPriceRel>>(obj);
        }

        public static IEnumerable<OfferOfferPriceRelDto> ToDtoList(this IEnumerable<OfferOfferPriceRel> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<OfferOfferPriceRel>, IEnumerable<OfferOfferPriceRelDto>>(obj);
        }

        public static Task<IEnumerable<OfferOfferPriceRel>> ToEntityListAsync(
            this Task<IEnumerable<OfferOfferPriceRelDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<OfferOfferPriceRelDto>, IEnumerable<OfferOfferPriceRel>>(obj);
        }

        public static Task<IEnumerable<OfferOfferPriceRelDto>> ToDtoListAsync(
            this Task<IEnumerable<OfferOfferPriceRel>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<OfferOfferPriceRel>, IEnumerable<OfferOfferPriceRelDto>>(obj);
        }

        public static Task<OfferOfferPriceRel> ToEntityAsync(this Task<OfferOfferPriceRelDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<OfferOfferPriceRelDto, OfferOfferPriceRel>(obj);
        }

        public static Task<OfferOfferPriceRelDto> ToDtoAsync(this Task<OfferOfferPriceRel> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<OfferOfferPriceRel, OfferOfferPriceRelDto>(obj);
        }
    }
}