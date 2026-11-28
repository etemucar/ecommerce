using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class PartyRoleTypeDto : DtoBase
    {
        public PartyRoleTypeDto()
        {

        }
        
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string PartyRoleTypeCd { get; set; }
        
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Name { get; set; }
        
        public string? Description { get; set; }

    }

    public static class PartyRoleTypeExtensions
    {
        public static PartyRoleType ToEntity(this PartyRoleTypeDto obj)
        {
            return ECommerceMapper.Mapper.Map<PartyRoleTypeDto, PartyRoleType>(obj);
        }

        public static PartyRoleTypeDto ToDto(this PartyRoleType obj)
        {
            return ECommerceMapper.Mapper.Map<PartyRoleType, PartyRoleTypeDto>(obj);
        }

        public static IEnumerable<PartyRoleType> ToEntityList(this IEnumerable<PartyRoleTypeDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<PartyRoleTypeDto>, IEnumerable<PartyRoleType>>(obj);
        }

        public static IEnumerable<PartyRoleTypeDto> ToDtoList(this IEnumerable<PartyRoleType> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<PartyRoleType>, IEnumerable<PartyRoleTypeDto>>(obj);
        }

        public static Task<IEnumerable<PartyRoleType>> ToEntityListAsync(
            this Task<IEnumerable<PartyRoleTypeDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<PartyRoleTypeDto>, IEnumerable<PartyRoleType>>(obj);
        }

        public static Task<IEnumerable<PartyRoleTypeDto>> ToDtoListAsync(
            this Task<IEnumerable<PartyRoleType>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<PartyRoleType>, IEnumerable<PartyRoleTypeDto>>(obj);
        }

        public static Task<PartyRoleType> ToEntityAsync(this Task<PartyRoleTypeDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<PartyRoleTypeDto, PartyRoleType>(obj);
        }

        public static Task<PartyRoleTypeDto> ToDtoAsync(this Task<PartyRoleType> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<PartyRoleType, PartyRoleTypeDto>(obj);
        }
    }
}