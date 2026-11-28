using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class ShoppingCartItemDto : DtoBase
    {
        public ShoppingCartItemDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int ShoppingCartId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int OfferSrelId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int Quantity { get; set; } 

        public string Action { get; set; } 

    }

    public static class ShoppingCartItemExtensions
    {
        public static ShoppingCartItem ToEntity(this ShoppingCartItemDto obj)
        {
            return ECommerceMapper.Mapper.Map<ShoppingCartItemDto, ShoppingCartItem>(obj);
        }

        public static ShoppingCartItemDto ToDto(this ShoppingCartItem obj)
        {
            return ECommerceMapper.Mapper.Map<ShoppingCartItem, ShoppingCartItemDto>(obj);
        }

        public static IEnumerable<ShoppingCartItem> ToEntityList(this IEnumerable<ShoppingCartItemDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<ShoppingCartItemDto>, IEnumerable<ShoppingCartItem>>(obj);
        }

        public static IEnumerable<ShoppingCartItemDto> ToDtoList(this IEnumerable<ShoppingCartItem> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<ShoppingCartItem>, IEnumerable<ShoppingCartItemDto>>(obj);
        }

        public static Task<IEnumerable<ShoppingCartItem>> ToEntityListAsync(
            this Task<IEnumerable<ShoppingCartItemDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<ShoppingCartItemDto>, IEnumerable<ShoppingCartItem>>(obj);
        }

        public static Task<IEnumerable<ShoppingCartItemDto>> ToDtoListAsync(
            this Task<IEnumerable<ShoppingCartItem>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<ShoppingCartItem>, IEnumerable<ShoppingCartItemDto>>(obj);
        }

        public static Task<ShoppingCartItem> ToEntityAsync(this Task<ShoppingCartItemDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<ShoppingCartItemDto, ShoppingCartItem>(obj);
        }

        public static Task<ShoppingCartItemDto> ToDtoAsync(this Task<ShoppingCartItem> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<ShoppingCartItem, ShoppingCartItemDto>(obj);
        }
    }
}