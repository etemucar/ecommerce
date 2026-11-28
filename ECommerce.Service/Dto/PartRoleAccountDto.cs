using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class PartyRoleAccountDto : DtoBase
    {
        public PartyRoleAccountDto()
        {
            
        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int PartyRoleId { get; set; }

        [MaxLength(3)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string CurrencyId { get; set; }

    }

    public static class PartyRoleAccountExtensions
    {
        public static PartyRoleAccount ToEntity(this PartyRoleAccountDto obj)
        {
            return ECommerceMapper.Mapper.Map<PartyRoleAccountDto, PartyRoleAccount>(obj);
        }

        public static PartyRoleAccountDto ToDto(this PartyRoleAccount obj)
        {
            return ECommerceMapper.Mapper.Map<PartyRoleAccount, PartyRoleAccountDto>(obj);
        }


        public static IEnumerable<PartyRoleAccount> ToEntityList(this IEnumerable<PartyRoleAccountDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<PartyRoleAccountDto>, IEnumerable<PartyRoleAccount>>(obj);
        }

        public static IEnumerable<PartyRoleAccountDto> ToDtoList(this IEnumerable<PartyRoleAccount> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<PartyRoleAccount>, IEnumerable<PartyRoleAccountDto>>(obj);
        }

        public static Task<IEnumerable<PartyRoleAccount>> ToEntityListAsync(
            this Task<IEnumerable<PartyRoleAccountDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<PartyRoleAccountDto>, IEnumerable<PartyRoleAccount>>(obj);
        }

        public static Task<IEnumerable<PartyRoleAccountDto>> ToDtoListAsync(
            this Task<IEnumerable<PartyRoleAccount>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<PartyRoleAccount>, IEnumerable<PartyRoleAccountDto>>(obj);
        }

        public static Task<PartyRoleAccount> ToEntityAsync(this Task<PartyRoleAccountDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<PartyRoleAccountDto, PartyRoleAccount>(obj);
        }

        public static Task<PartyRoleAccountDto> ToDtoAsync(this Task<PartyRoleAccount> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<PartyRoleAccount, PartyRoleAccountDto>(obj);
        }
    }
}