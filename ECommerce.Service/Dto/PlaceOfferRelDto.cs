using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class PlaceOfferRelDto : DtoBase
    {
        public PlaceOfferRelDto()
        {

        }

        public PlaceOfferRelDto(int placeId, int offerId, int offerStock)
        {
            PlaceId = placeId;
            OfferId = offerId;
            OfferStock = offerStock;
        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int PlaceId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int OfferId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int OfferStock { get; set; }

    }

    public static class PlaceOfferRelExtensions
    {
        public static PlaceOfferRel ToEntity(this PlaceOfferRelDto obj)
        {
            return ECommerceMapper.Mapper.Map<PlaceOfferRelDto, PlaceOfferRel>(obj);
        }

        public static PlaceOfferRelDto ToDto(this PlaceOfferRel obj)
        {
            return ECommerceMapper.Mapper.Map<PlaceOfferRel, PlaceOfferRelDto>(obj);
        }

        public static IEnumerable<PlaceOfferRel> ToEntityList(this IEnumerable<PlaceOfferRelDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<PlaceOfferRelDto>, IEnumerable<PlaceOfferRel>>(obj);
        }

        public static IEnumerable<PlaceOfferRelDto> ToDtoList(this IEnumerable<PlaceOfferRel> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<PlaceOfferRel>, IEnumerable<PlaceOfferRelDto>>(obj);
        }

        public static Task<IEnumerable<PlaceOfferRel>> ToEntityListAsync(
            this Task<IEnumerable<PlaceOfferRelDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<PlaceOfferRelDto>, IEnumerable<PlaceOfferRel>>(obj);
        }

        public static Task<IEnumerable<PlaceOfferRelDto>> ToDtoListAsync(
            this Task<IEnumerable<PlaceOfferRel>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<PlaceOfferRel>, IEnumerable<PlaceOfferRelDto>>(obj);
        }

        public static Task<PlaceOfferRel> ToEntityAsync(this Task<PlaceOfferRelDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<PlaceOfferRelDto, PlaceOfferRel>(obj);
        }

        public static Task<PlaceOfferRelDto> ToDtoAsync(this Task<PlaceOfferRel> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<PlaceOfferRel, PlaceOfferRelDto>(obj);
        }
    }
}