using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class PartyRoleTypePermissionRelDto : DtoBase
    {
        public PartyRoleTypePermissionRelDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int PartyId { get; set; }
        
        public int? IndividualId { get; set; }

        public int? OrganizationId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int PartyRoleTypePermissionRelType { get; set; }

        public int StId { get; set; }

        public int LogicalDeleteKey { get; set; }

    }

    public static class PartyRoleTypePermissionRelExtensions
    {
        public static PartyRoleTypePermissionRel ToEntity(this PartyRoleTypePermissionRelDto obj)
        {
            return ECommerceMapper.Mapper.Map<PartyRoleTypePermissionRelDto, PartyRoleTypePermissionRel>(obj);
        }

        public static PartyRoleTypePermissionRelDto ToDto(this PartyRoleTypePermissionRel obj)
        {
            return ECommerceMapper.Mapper.Map<PartyRoleTypePermissionRel, PartyRoleTypePermissionRelDto>(obj);
        }

        public static IEnumerable<PartyRoleTypePermissionRel> ToEntityList(this IEnumerable<PartyRoleTypePermissionRelDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<PartyRoleTypePermissionRelDto>, IEnumerable<PartyRoleTypePermissionRel>>(obj);
        }

        public static IEnumerable<PartyRoleTypePermissionRelDto> ToDtoList(this IEnumerable<PartyRoleTypePermissionRel> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<PartyRoleTypePermissionRel>, IEnumerable<PartyRoleTypePermissionRelDto>>(obj);
        }

        public static Task<IEnumerable<PartyRoleTypePermissionRel>> ToEntityListAsync(
            this Task<IEnumerable<PartyRoleTypePermissionRelDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<PartyRoleTypePermissionRelDto>, IEnumerable<PartyRoleTypePermissionRel>>(obj);
        }

        public static Task<IEnumerable<PartyRoleTypePermissionRelDto>> ToDtoListAsync(
            this Task<IEnumerable<PartyRoleTypePermissionRel>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<PartyRoleTypePermissionRel>, IEnumerable<PartyRoleTypePermissionRelDto>>(obj);
        }

        public static Task<PartyRoleTypePermissionRel> ToEntityAsync(this Task<PartyRoleTypePermissionRelDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<PartyRoleTypePermissionRelDto, PartyRoleTypePermissionRel>(obj);
        }

        public static Task<PartyRoleTypePermissionRelDto> ToDtoAsync(this Task<PartyRoleTypePermissionRel> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<PartyRoleTypePermissionRel, PartyRoleTypePermissionRelDto>(obj);
        }
    }
}