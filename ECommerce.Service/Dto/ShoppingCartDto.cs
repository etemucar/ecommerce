using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class ShoppingCartDto : DtoBase
    {
        public ShoppingCartDto()
        {

        }

        public int OrganizationId { get; set; }

        public int PartyId { get; set; }

        public int PartyRoleId { get; set; }

        public DateOnly? ShoppingCartExpiresDate { get; set; }
    
        public DateOnly? LastUpdateDate { get; set; }


    }

    public static class ShoppingCartExtensions
    {
        public static ShoppingCart ToEntity(this ShoppingCartDto obj)
        {
            return ECommerceMapper.Mapper.Map<ShoppingCartDto, ShoppingCart>(obj);
        }

        public static ShoppingCartDto ToDto(this ShoppingCart obj)
        {
            return ECommerceMapper.Mapper.Map<ShoppingCart, ShoppingCartDto>(obj);
        }

        public static IEnumerable<ShoppingCart> ToEntityList(this IEnumerable<ShoppingCartDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<ShoppingCartDto>, IEnumerable<ShoppingCart>>(obj);
        }

        public static IEnumerable<ShoppingCartDto> ToDtoList(this IEnumerable<ShoppingCart> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<ShoppingCart>, IEnumerable<ShoppingCartDto>>(obj);
        }

        public static Task<IEnumerable<ShoppingCart>> ToEntityListAsync(
            this Task<IEnumerable<ShoppingCartDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<ShoppingCartDto>, IEnumerable<ShoppingCart>>(obj);
        }

        public static Task<IEnumerable<ShoppingCartDto>> ToDtoListAsync(
            this Task<IEnumerable<ShoppingCart>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<ShoppingCart>, IEnumerable<ShoppingCartDto>>(obj);
        }

        public static Task<ShoppingCart> ToEntityAsync(this Task<ShoppingCartDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<ShoppingCartDto, ShoppingCart>(obj);
        }

        public static Task<ShoppingCartDto> ToDtoAsync(this Task<ShoppingCart> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<ShoppingCart, ShoppingCartDto>(obj);
        }
    }
}