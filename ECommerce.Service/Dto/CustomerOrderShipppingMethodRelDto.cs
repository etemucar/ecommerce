using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class CustomerOrderShipppingMethodRelDto : DtoBase
    {
        public CustomerOrderShipppingMethodRelDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int CustomerOrderId { get; set; }
    
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int ShippingMethodId { get; set; }

    }

    public static class CustomerOrderShipppingMethodRelExtensions
    {
        public static CustomerOrderShipppingMethodRel ToEntity(this CustomerOrderShipppingMethodRelDto obj)
        {
            return ECommerceMapper.Mapper.Map<CustomerOrderShipppingMethodRelDto, CustomerOrderShipppingMethodRel>(obj);
        }

        public static CustomerOrderShipppingMethodRelDto ToDto(this CustomerOrderShipppingMethodRel obj)
        {
            return ECommerceMapper.Mapper.Map<CustomerOrderShipppingMethodRel, CustomerOrderShipppingMethodRelDto>(obj);
        }

        public static IEnumerable<CustomerOrderShipppingMethodRel> ToEntityList(this IEnumerable<CustomerOrderShipppingMethodRelDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<CustomerOrderShipppingMethodRelDto>, IEnumerable<CustomerOrderShipppingMethodRel>>(obj);
        }

        public static IEnumerable<CustomerOrderShipppingMethodRelDto> ToDtoList(this IEnumerable<CustomerOrderShipppingMethodRel> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<CustomerOrderShipppingMethodRel>, IEnumerable<CustomerOrderShipppingMethodRelDto>>(obj);
        }

        public static Task<IEnumerable<CustomerOrderShipppingMethodRel>> ToEntityListAsync(
            this Task<IEnumerable<CustomerOrderShipppingMethodRelDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<CustomerOrderShipppingMethodRelDto>, IEnumerable<CustomerOrderShipppingMethodRel>>(obj);
        }

        public static Task<IEnumerable<CustomerOrderShipppingMethodRelDto>> ToDtoListAsync(
            this Task<IEnumerable<CustomerOrderShipppingMethodRel>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<CustomerOrderShipppingMethodRel>, IEnumerable<CustomerOrderShipppingMethodRelDto>>(obj);
        }

        public static Task<CustomerOrderShipppingMethodRel> ToEntityAsync(this Task<CustomerOrderShipppingMethodRelDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<CustomerOrderShipppingMethodRelDto, CustomerOrderShipppingMethodRel>(obj);
        }

        public static Task<CustomerOrderShipppingMethodRelDto> ToDtoAsync(this Task<CustomerOrderShipppingMethodRel> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<CustomerOrderShipppingMethodRel, CustomerOrderShipppingMethodRelDto>(obj);
        }
    }
}