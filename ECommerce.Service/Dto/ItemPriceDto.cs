using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class ItemPriceDto : DtoBase
    {
        public ItemPriceDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string EntityType { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int EntityId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int OfferPriceId { get; set; }  //ONETIME / DISCOUNT / ALLOWANCE

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string OfferPriceTypeCd { get; set; }  //ONETIME / DISCOUNT / ALLOWANCE

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public decimal Price { get; set; }  

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string CurrencyCode { get; set; }

    }

    public static class ItemPriceExtensions
    {
        public static ItemPrice ToEntity(this ItemPriceDto obj)
        {
            return ECommerceMapper.Mapper.Map<ItemPriceDto, ItemPrice>(obj);
        }

        public static ItemPriceDto ToDto(this ItemPrice obj)
        {
            return ECommerceMapper.Mapper.Map<ItemPrice, ItemPriceDto>(obj);
        }

        public static IEnumerable<ItemPrice> ToEntityList(this IEnumerable<ItemPriceDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<ItemPriceDto>, IEnumerable<ItemPrice>>(obj);
        }

        public static IEnumerable<ItemPriceDto> ToDtoList(this IEnumerable<ItemPrice> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<ItemPrice>, IEnumerable<ItemPriceDto>>(obj);
        }

        public static Task<IEnumerable<ItemPrice>> ToEntityListAsync(
            this Task<IEnumerable<ItemPriceDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<ItemPriceDto>, IEnumerable<ItemPrice>>(obj);
        }

        public static Task<IEnumerable<ItemPriceDto>> ToDtoListAsync(
            this Task<IEnumerable<ItemPrice>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<ItemPrice>, IEnumerable<ItemPriceDto>>(obj);
        }

        public static Task<ItemPrice> ToEntityAsync(this Task<ItemPriceDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<ItemPriceDto, ItemPrice>(obj);
        }

        public static Task<ItemPriceDto> ToDtoAsync(this Task<ItemPrice> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<ItemPrice, ItemPriceDto>(obj);
        }
    }
}