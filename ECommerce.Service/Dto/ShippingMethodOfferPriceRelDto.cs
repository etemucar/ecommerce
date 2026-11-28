using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class ShippingMethodOfferPriceRelDto : DtoBase
    {
        public ShippingMethodOfferPriceRelDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int ShippingMethodId { get; set; } 

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int OfferPriceId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public DateOnly ValidFrom { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public DateOnly ValidThru { get; set; }    }

    public static class ShippingMethodOfferPriceRelExtensions
    {
        public static ShippingMethodOfferPriceRel ToEntity(this ShippingMethodOfferPriceRelDto obj)
        {
            return ECommerceMapper.Mapper.Map<ShippingMethodOfferPriceRelDto, ShippingMethodOfferPriceRel>(obj);
        }

        public static ShippingMethodOfferPriceRelDto ToDto(this ShippingMethodOfferPriceRel obj)
        {
            return ECommerceMapper.Mapper.Map<ShippingMethodOfferPriceRel, ShippingMethodOfferPriceRelDto>(obj);
        }

        public static IEnumerable<ShippingMethodOfferPriceRel> ToEntityList(this IEnumerable<ShippingMethodOfferPriceRelDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<ShippingMethodOfferPriceRelDto>, IEnumerable<ShippingMethodOfferPriceRel>>(obj);
        }

        public static IEnumerable<ShippingMethodOfferPriceRelDto> ToDtoList(this IEnumerable<ShippingMethodOfferPriceRel> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<ShippingMethodOfferPriceRel>, IEnumerable<ShippingMethodOfferPriceRelDto>>(obj);
        }

        public static Task<IEnumerable<ShippingMethodOfferPriceRel>> ToEntityListAsync(
            this Task<IEnumerable<ShippingMethodOfferPriceRelDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<ShippingMethodOfferPriceRelDto>, IEnumerable<ShippingMethodOfferPriceRel>>(obj);
        }

        public static Task<IEnumerable<ShippingMethodOfferPriceRelDto>> ToDtoListAsync(
            this Task<IEnumerable<ShippingMethodOfferPriceRel>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<ShippingMethodOfferPriceRel>, IEnumerable<ShippingMethodOfferPriceRelDto>>(obj);
        }

        public static Task<ShippingMethodOfferPriceRel> ToEntityAsync(this Task<ShippingMethodOfferPriceRelDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<ShippingMethodOfferPriceRelDto, ShippingMethodOfferPriceRel>(obj);
        }

        public static Task<ShippingMethodOfferPriceRelDto> ToDtoAsync(this Task<ShippingMethodOfferPriceRel> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<ShippingMethodOfferPriceRel, ShippingMethodOfferPriceRelDto>(obj);
        }
    }
}