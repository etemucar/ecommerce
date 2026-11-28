using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class CustomerOrderItemDto : DtoBase
    {
        public CustomerOrderItemDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int CustomerOrderId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int OfferFromId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int OfferToId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal ItemPrice { get; set; } // ((UnitPrice - DiscountAmount) - TaxAmount) * Quantity
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string CurrencyCode { get; set; }
        public decimal Weight { get; set; }
        public decimal Dimensions { get; set; }
        public int? ReturnedQuantity { get; set; }
        public string? ReturnReason { get; set; }
        public int? ReturnStatusId { get; set; } 

    }

    public static class CustomerOrderItemExtensions
    {
        public static CustomerOrderItem ToEntity(this CustomerOrderItemDto obj)
        {
            return ECommerceMapper.Mapper.Map<CustomerOrderItemDto, CustomerOrderItem>(obj);
        }

        public static CustomerOrderItemDto ToDto(this CustomerOrderItem obj)
        {
            return ECommerceMapper.Mapper.Map<CustomerOrderItem, CustomerOrderItemDto>(obj);
        }

        public static IEnumerable<CustomerOrderItem> ToEntityList(this IEnumerable<CustomerOrderItemDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<CustomerOrderItemDto>, IEnumerable<CustomerOrderItem>>(obj);
        }

        public static IEnumerable<CustomerOrderItemDto> ToDtoList(this IEnumerable<CustomerOrderItem> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<CustomerOrderItem>, IEnumerable<CustomerOrderItemDto>>(obj);
        }

        public static Task<IEnumerable<CustomerOrderItem>> ToEntityListAsync(
            this Task<IEnumerable<CustomerOrderItemDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<CustomerOrderItemDto>, IEnumerable<CustomerOrderItem>>(obj);
        }

        public static Task<IEnumerable<CustomerOrderItemDto>> ToDtoListAsync(
            this Task<IEnumerable<CustomerOrderItem>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<CustomerOrderItem>, IEnumerable<CustomerOrderItemDto>>(obj);
        }

        public static Task<CustomerOrderItem> ToEntityAsync(this Task<CustomerOrderItemDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<CustomerOrderItemDto, CustomerOrderItem>(obj);
        }

        public static Task<CustomerOrderItemDto> ToDtoAsync(this Task<CustomerOrderItem> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<CustomerOrderItem, CustomerOrderItemDto>(obj);
        }
    }
}