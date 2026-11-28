using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class OfferPriceDetailDto : DtoBase
    {
        public OfferPriceDetailDto()
        {

        }

        public int OfferPriceId { get; set; }

        public decimal Price { get; set; }

        public string PriceUnitTypeCd { get; set; }

        public DateOnly ValidFrom { get; set; }

        public DateOnly ValidThru { get; set; }

    }

    public static class OfferPriceDetailExtensions
    {
        public static OfferPriceDetail ToEntity(this OfferPriceDetailDto obj)
        {
            return ECommerceMapper.Mapper.Map<OfferPriceDetailDto, OfferPriceDetail>(obj);
        }

        public static OfferPriceDetailDto ToDto(this OfferPriceDetail obj)
        {
            return ECommerceMapper.Mapper.Map<OfferPriceDetail, OfferPriceDetailDto>(obj);
        }

        public static IEnumerable<OfferPriceDetail> ToEntityList(this IEnumerable<OfferPriceDetailDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<OfferPriceDetailDto>, IEnumerable<OfferPriceDetail>>(obj);
        }

        public static IEnumerable<OfferPriceDetailDto> ToDtoList(this IEnumerable<OfferPriceDetail> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<OfferPriceDetail>, IEnumerable<OfferPriceDetailDto>>(obj);
        }

        public static Task<IEnumerable<OfferPriceDetail>> ToEntityListAsync(
            this Task<IEnumerable<OfferPriceDetailDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<OfferPriceDetailDto>, IEnumerable<OfferPriceDetail>>(obj);
        }

        public static Task<IEnumerable<OfferPriceDetailDto>> ToDtoListAsync(
            this Task<IEnumerable<OfferPriceDetail>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<OfferPriceDetail>, IEnumerable<OfferPriceDetailDto>>(obj);
        }

        public static Task<OfferPriceDetail> ToEntityAsync(this Task<OfferPriceDetailDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<OfferPriceDetailDto, OfferPriceDetail>(obj);
        }

        public static Task<OfferPriceDetailDto> ToDtoAsync(this Task<OfferPriceDetail> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<OfferPriceDetail, OfferPriceDetailDto>(obj);
        }
    }
}