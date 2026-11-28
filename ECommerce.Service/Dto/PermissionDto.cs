using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class PermissionDto : DtoBase
    {
        public PermissionDto()
        {

        }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string PermissionName { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Function { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Route { get; set; }

        public int StId { get; set; }

        public int LogicalDeleteKey { get; set; }


    }

    public static class PermissionExtensions
    {
        public static Permission ToEntity(this PermissionDto obj)
        {
            return ECommerceMapper.Mapper.Map<PermissionDto, Permission>(obj);
        }

        public static PermissionDto ToDto(this Permission obj)
        {
            return ECommerceMapper.Mapper.Map<Permission, PermissionDto>(obj);
        }

        public static IEnumerable<Permission> ToEntityList(this IEnumerable<PermissionDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<PermissionDto>, IEnumerable<Permission>>(obj);
        }

        public static IEnumerable<PermissionDto> ToDtoList(this IEnumerable<Permission> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<Permission>, IEnumerable<PermissionDto>>(obj);
        }

        public static Task<IEnumerable<Permission>> ToEntityListAsync(
            this Task<IEnumerable<PermissionDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<PermissionDto>, IEnumerable<Permission>>(obj);
        }

        public static Task<IEnumerable<PermissionDto>> ToDtoListAsync(
            this Task<IEnumerable<Permission>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<Permission>, IEnumerable<PermissionDto>>(obj);
        }

        public static Task<Permission> ToEntityAsync(this Task<PermissionDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<PermissionDto, Permission>(obj);
        }

        public static Task<PermissionDto> ToDtoAsync(this Task<Permission> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<Permission, PermissionDto>(obj);
        }
    }
}