using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class InventoryStockDto : DtoBase
    {
        public InventoryStockDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int ProductSpecId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int Quantity { get; set; }

        public int QuantityLowLevel { get; set; }

    }

    public static class InventoryStockExtensions
    {
        public static InventoryStock ToEntity(this InventoryStockDto obj)
        {
            return ECommerceMapper.Mapper.Map<InventoryStockDto, InventoryStock>(obj);
        }

        public static InventoryStockDto ToDto(this InventoryStock obj)
        {
            return ECommerceMapper.Mapper.Map<InventoryStock, InventoryStockDto>(obj);
        }

        public static IEnumerable<InventoryStock> ToEntityList(this IEnumerable<InventoryStockDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<InventoryStockDto>, IEnumerable<InventoryStock>>(obj);
        }

        public static IEnumerable<InventoryStockDto> ToDtoList(this IEnumerable<InventoryStock> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<InventoryStock>, IEnumerable<InventoryStockDto>>(obj);
        }

        public static Task<IEnumerable<InventoryStock>> ToEntityListAsync(
            this Task<IEnumerable<InventoryStockDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<InventoryStockDto>, IEnumerable<InventoryStock>>(obj);
        }

        public static Task<IEnumerable<InventoryStockDto>> ToDtoListAsync(
            this Task<IEnumerable<InventoryStock>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<InventoryStock>, IEnumerable<InventoryStockDto>>(obj);
        }

        public static Task<InventoryStock> ToEntityAsync(this Task<InventoryStockDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<InventoryStockDto, InventoryStock>(obj);
        }

        public static Task<InventoryStockDto> ToDtoAsync(this Task<InventoryStock> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<InventoryStock, InventoryStockDto>(obj);
        }
    }
}