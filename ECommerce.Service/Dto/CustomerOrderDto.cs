using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class CustomerOrderDto : DtoBase
    {
        public CustomerOrderDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int PartyId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int PartyRoleId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int BusinessInterId { get; set; }

        public int? QuoteId { get; set; }

        [MaxLength(50), Required(ErrorMessage = "Bu alan zorunlu")]
        public string OrderNumber { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public DateTime OrderDate { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public decimal TotalAmount { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public decimal TaxAmount { get; set; }

        public decimal DiscountAmount { get; set; }

        public decimal ShippingCost { get; set; }

        public string CurrencyCode { get; set; }

        public string PaymentMethodId { get; set; }  //CREDIT_CARD / TRANSFER / HOME_COLLECT

        public int PaymentStatusId { get; set; } // DRAFT / PENDING_PAYMENT / PAID, PROCESSING

        public int ShippingMethodId { get; set; }

        public int ShippingAddressId { get; set; }

        public int BillingAddressId { get; set; }

        public DateOnly? ExpectedDeliveryDate { get; set; }

        public DateOnly ActualDeliveryDate { get; set; }

        public int SaleChannelId { get; set; }

    }

    public static class CustomerOrderExtensions
    {
        public static CustomerOrder ToEntity(this CustomerOrderDto obj)
        {
            return ECommerceMapper.Mapper.Map<CustomerOrderDto, CustomerOrder>(obj);
        }

        public static CustomerOrderDto ToDto(this CustomerOrder obj)
        {
            return ECommerceMapper.Mapper.Map<CustomerOrder, CustomerOrderDto>(obj);
        }

        public static IEnumerable<CustomerOrder> ToEntityList(this IEnumerable<CustomerOrderDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<CustomerOrderDto>, IEnumerable<CustomerOrder>>(obj);
        }

        public static IEnumerable<CustomerOrderDto> ToDtoList(this IEnumerable<CustomerOrder> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<CustomerOrder>, IEnumerable<CustomerOrderDto>>(obj);
        }

        public static Task<IEnumerable<CustomerOrder>> ToEntityListAsync(
            this Task<IEnumerable<CustomerOrderDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<CustomerOrderDto>, IEnumerable<CustomerOrder>>(obj);
        }

        public static Task<IEnumerable<CustomerOrderDto>> ToDtoListAsync(
            this Task<IEnumerable<CustomerOrder>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<CustomerOrder>, IEnumerable<CustomerOrderDto>>(obj);
        }

        public static Task<CustomerOrder> ToEntityAsync(this Task<CustomerOrderDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<CustomerOrderDto, CustomerOrder>(obj);
        }

        public static Task<CustomerOrderDto> ToDtoAsync(this Task<CustomerOrder> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<CustomerOrder, CustomerOrderDto>(obj);
        }
    }
}