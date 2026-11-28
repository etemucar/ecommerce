using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class AddressDto : DtoBase
    {
        public AddressDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int CountryId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int CityId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int DistrictId { get; set; }

        public int? NeighborhoodId { get; set; }

        public string? Street { get; set; }

        public string? PostalCode { get; set; }

        public string? StreetLine1 { get; set; }

        public string? StreetLine2 { get; set; }
        
    }

    public static class AddressExtensions
    {
        public static Address ToEntity(this AddressDto obj)
        {
            return ECommerceMapper.Mapper.Map<AddressDto, Address>(obj);
        }

        public static AddressDto ToDto(this Address obj)
        {
            return ECommerceMapper.Mapper.Map<Address, AddressDto>(obj);
        }

        public static IEnumerable<Address> ToEntityList(this IEnumerable<AddressDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<AddressDto>, IEnumerable<Address>>(obj);
        }

        public static IEnumerable<AddressDto> ToDtoList(this IEnumerable<Address> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<Address>, IEnumerable<AddressDto>>(obj);
        }

        public static Task<IEnumerable<Address>> ToEntityListAsync(
            this Task<IEnumerable<AddressDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<AddressDto>, IEnumerable<Address>>(obj);
        }

        public static Task<IEnumerable<AddressDto>> ToDtoListAsync(
            this Task<IEnumerable<Address>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<Address>, IEnumerable<AddressDto>>(obj);
        }

        public static Task<Address> ToEntityAsync(this Task<AddressDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<AddressDto, Address>(obj);
        }

        public static Task<AddressDto> ToDtoAsync(this Task<Address> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<Address, AddressDto>(obj);
        }
    }
}