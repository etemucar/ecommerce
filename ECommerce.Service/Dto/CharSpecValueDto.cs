using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class CharSpecValueDto : DtoBase
    {
        public CharSpecValueDto()
        {

        }

        public int CharSpecId { get; set; }

        public string CharSpecValueCd { get; set; }

        public string? Description { get; set; }

        public string UnitTypeCd { get; set; } //gr. / kg. / lt. /  mt. / cm.

        public int IsDefault { get; set; }

    }

    public static class CharSpecValueExtensions
    {
        public static CharSpecValue ToEntity(this CharSpecValueDto obj)
        {
            return ECommerceMapper.Mapper.Map<CharSpecValueDto, CharSpecValue>(obj);
        }

        public static CharSpecValueDto ToDto(this CharSpecValue obj)
        {
            return ECommerceMapper.Mapper.Map<CharSpecValue, CharSpecValueDto>(obj);
        }

        public static IEnumerable<CharSpecValue> ToEntityList(this IEnumerable<CharSpecValueDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<CharSpecValueDto>, IEnumerable<CharSpecValue>>(obj);
        }

        public static IEnumerable<CharSpecValueDto> ToDtoList(this IEnumerable<CharSpecValue> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<CharSpecValue>, IEnumerable<CharSpecValueDto>>(obj);
        }

        public static Task<IEnumerable<CharSpecValue>> ToEntityListAsync(
            this Task<IEnumerable<CharSpecValueDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<CharSpecValueDto>, IEnumerable<CharSpecValue>>(obj);
        }

        public static Task<IEnumerable<CharSpecValueDto>> ToDtoListAsync(
            this Task<IEnumerable<CharSpecValue>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<CharSpecValue>, IEnumerable<CharSpecValueDto>>(obj);
        }

        public static Task<CharSpecValue> ToEntityAsync(this Task<CharSpecValueDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<CharSpecValueDto, CharSpecValue>(obj);
        }

        public static Task<CharSpecValueDto> ToDtoAsync(this Task<CharSpecValue> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<CharSpecValue, CharSpecValueDto>(obj);
        }
    }
}