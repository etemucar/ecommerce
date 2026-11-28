using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class OfferPriceDto : DtoBase
    {
        public OfferPriceDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int OrganizationId { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string OfferPriceTypeCd { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Name { get; set; }

        [MaxLength(250)]
        public string? Description { get; set; }

        public int? RunFrequency { get; set; }

        [MaxLength(50)]
        public string? RunFrequencyTypeCd { get; set; }

        public string CurrencyCode { get; set; }

    }

    public static class OfferPriceExtensions
    {
        public static OfferPrice ToEntity(this OfferPriceDto obj)
        {
            return ECommerceMapper.Mapper.Map<OfferPriceDto, OfferPrice>(obj);
        }

        public static OfferPriceDto ToDto(this OfferPrice obj)
        {
            return ECommerceMapper.Mapper.Map<OfferPrice, OfferPriceDto>(obj);
        }

        public static IEnumerable<OfferPrice> ToEntityList(this IEnumerable<OfferPriceDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<OfferPriceDto>, IEnumerable<OfferPrice>>(obj);
        }

        public static IEnumerable<OfferPriceDto> ToDtoList(this IEnumerable<OfferPrice> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<OfferPrice>, IEnumerable<OfferPriceDto>>(obj);
        }

        public static Task<IEnumerable<OfferPrice>> ToEntityListAsync(
            this Task<IEnumerable<OfferPriceDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<OfferPriceDto>, IEnumerable<OfferPrice>>(obj);
        }

        public static Task<IEnumerable<OfferPriceDto>> ToDtoListAsync(
            this Task<IEnumerable<OfferPrice>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<OfferPrice>, IEnumerable<OfferPriceDto>>(obj);
        }

        public static Task<OfferPrice> ToEntityAsync(this Task<OfferPriceDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<OfferPriceDto, OfferPrice>(obj);
        }

        public static Task<OfferPriceDto> ToDtoAsync(this Task<OfferPrice> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<OfferPrice, OfferPriceDto>(obj);
        }
    }
}
