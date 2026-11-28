using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class PartyRoleDto : DtoBase
    {

        public int PartyId { get; set; }
        
        public int? IndividualId { get; set; }

        public int? OrganizationId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int PartyRoleTypeId { get; set; }

        public PartyRoleDto()
        {

        }
        public PartyRoleDto(IndividualDto individualDto)
        {
            IndividualId = individualDto.Id;
            PartyId = individualDto.PartyId;
        }

        public PartyRoleDto(IndividualDto individualDto, int partyRoleTypeId)
        {
            IndividualId = individualDto.Id;
            PartyId = individualDto.PartyId;
            PartyRoleTypeId = partyRoleTypeId;
        }

        public PartyRoleDto(OrganizationDto organizationDto)
        {
            OrganizationId = organizationDto.Id;
            PartyId = organizationDto.PartyId;
        }

        public PartyRoleDto(OrganizationDto organizationDto, int partyRoleTypeId)
        {
            OrganizationId = organizationDto.Id;
            PartyId = organizationDto.PartyId;
            PartyRoleTypeId = partyRoleTypeId;
        }

    }

    public static class PartyRoleExtensions
    {
        public static PartyRole ToEntity(this PartyRoleDto obj)
        {
            return ECommerceMapper.Mapper.Map<PartyRoleDto, PartyRole>(obj);
        }

        public static PartyRoleDto ToDto(this PartyRole obj)
        {
            return ECommerceMapper.Mapper.Map<PartyRole, PartyRoleDto>(obj);
        }

        public static IEnumerable<PartyRole> ToEntityList(this IEnumerable<PartyRoleDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<PartyRoleDto>, IEnumerable<PartyRole>>(obj);
        }

        public static IEnumerable<PartyRoleDto> ToDtoList(this IEnumerable<PartyRole> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<PartyRole>, IEnumerable<PartyRoleDto>>(obj);
        }

        public static Task<IEnumerable<PartyRole>> ToEntityListAsync(
            this Task<IEnumerable<PartyRoleDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<PartyRoleDto>, IEnumerable<PartyRole>>(obj);
        }

        public static Task<IEnumerable<PartyRoleDto>> ToDtoListAsync(
            this Task<IEnumerable<PartyRole>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<PartyRole>, IEnumerable<PartyRoleDto>>(obj);
        }

        public static Task<PartyRole> ToEntityAsync(this Task<PartyRoleDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<PartyRoleDto, PartyRole>(obj);
        }

        public static Task<PartyRoleDto> ToDtoAsync(this Task<PartyRole> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<PartyRole, PartyRoleDto>(obj);
        }
    }
}