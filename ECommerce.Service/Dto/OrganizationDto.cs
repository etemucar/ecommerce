using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class OrganizationDto : DtoBase
    {
        public OrganizationDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int PartyId { get; set; }

        [MaxLength(250)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Name { get; set; }

        public string? TaxOffice { get; set; }

        public long TaxNumber { get; set; }

        public long IdentityNumber { get; set; }

        public string? TradeName { get; set; }

        public long TradeRegisterNumber { get; set; }

        public long MersisNo { get; set; }
        
    }

    public static class OrganizationExtensions
    {
        public static Organization ToEntity(this OrganizationDto obj)
        {
            return ECommerceMapper.Mapper.Map<OrganizationDto, Organization>(obj);
        }

        public static OrganizationDto ToDto(this Organization obj)
        {
            return ECommerceMapper.Mapper.Map<Organization, OrganizationDto>(obj);
        }


        public static IEnumerable<Organization> ToEntityList(this IEnumerable<OrganizationDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<OrganizationDto>, IEnumerable<Organization>>(obj);
        }

        public static IEnumerable<OrganizationDto> ToDtoList(this IEnumerable<Organization> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<Organization>, IEnumerable<OrganizationDto>>(obj);
        }

        public static Task<IEnumerable<Organization>> ToEntityListAsync(
            this Task<IEnumerable<OrganizationDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<OrganizationDto>, IEnumerable<Organization>>(obj);
        }

        public static Task<IEnumerable<OrganizationDto>> ToDtoListAsync(
            this Task<IEnumerable<Organization>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<Organization>, IEnumerable<OrganizationDto>>(obj);
        }

        public static Task<Organization> ToEntityAsync(this Task<OrganizationDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<OrganizationDto, Organization>(obj);
        }

        public static Task<OrganizationDto> ToDtoAsync(this Task<Organization> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<Organization, OrganizationDto>(obj);
        }
    }
}