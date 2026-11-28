using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class PartyDto : DtoBase
    {
        public PartyDto()
        {

        }
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int ParentId { get; set; }    

    }

    public static class PartyExtensions
    {
        public static Party ToEntity(this PartyDto obj)
        {
            return ECommerceMapper.Mapper.Map<PartyDto, Party>(obj);
        }

        public static PartyDto ToDto(this Party obj)
        {
            return ECommerceMapper.Mapper.Map<Party, PartyDto>(obj);
        }

        public static IEnumerable<Party> ToEntityList(this IEnumerable<PartyDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<PartyDto>, IEnumerable<Party>>(obj);
        }

        public static IEnumerable<PartyDto> ToDtoList(this IEnumerable<Party> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<Party>, IEnumerable<PartyDto>>(obj);
        }

        public static Task<IEnumerable<Party>> ToEntityListAsync(
            this Task<IEnumerable<PartyDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<PartyDto>, IEnumerable<Party>>(obj);
        }

        public static Task<IEnumerable<PartyDto>> ToDtoListAsync(
            this Task<IEnumerable<Party>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<Party>, IEnumerable<PartyDto>>(obj);
        }

        public static Task<Party> ToEntityAsync(this Task<PartyDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<PartyDto, Party>(obj);
        }

        public static Task<PartyDto> ToDtoAsync(this Task<Party> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<Party, PartyDto>(obj);
        }
    }
}