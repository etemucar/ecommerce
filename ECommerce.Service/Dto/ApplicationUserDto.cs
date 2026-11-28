using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class ApplicationUserDto : DtoBase
    {
        public ApplicationUserDto()
        {
        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int OrganizationId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int PartyRoleId;

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string EMail { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Password { get; set; }

    }

    public static class ApplicationUserExtensions
    {
        public static ApplicationUser ToEntity(this ApplicationUserDto obj)
        {
            return ECommerceMapper.Mapper.Map<ApplicationUserDto, ApplicationUser>(obj);
        }

        public static ApplicationUserDto ToDto(this ApplicationUser obj)
        {
            return ECommerceMapper.Mapper.Map<ApplicationUser, ApplicationUserDto>(obj);
        }

        public static IEnumerable<ApplicationUser> ToEntityList(this IEnumerable<ApplicationUserDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<ApplicationUserDto>, IEnumerable<ApplicationUser>>(obj);
        }

        public static IEnumerable<ApplicationUserDto> ToDtoList(this IEnumerable<ApplicationUser> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<ApplicationUser>, IEnumerable<ApplicationUserDto>>(obj);
        }

        public static Task<IEnumerable<ApplicationUser>> ToEntityListAsync(
            this Task<IEnumerable<ApplicationUserDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<ApplicationUserDto>, IEnumerable<ApplicationUser>>(obj);
        }

        public static Task<IEnumerable<ApplicationUserDto>> ToDtoListAsync(
            this Task<IEnumerable<ApplicationUser>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<ApplicationUser>, IEnumerable<ApplicationUserDto>>(obj);
        }

        public static Task<ApplicationUser> ToEntityAsync(this Task<ApplicationUserDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<ApplicationUserDto, ApplicationUser>(obj);
        }

        public static Task<ApplicationUserDto> ToDtoAsync(this Task<ApplicationUser> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<ApplicationUser, ApplicationUserDto>(obj);
        }
    }
}