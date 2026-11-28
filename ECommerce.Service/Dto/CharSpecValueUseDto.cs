using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class CharSpecValueUseDto : DtoBase
    {
        public CharSpecValueUseDto()
        {

        }

        public CharSpecValueUseDto(CharSpecUseDto charSpecUseDto, CharSpecValueDto charSpecValueDto)
        {
            CharSpecUseId = charSpecUseDto.Id;
            CharSpecValueId = charSpecValueDto.Id;
            UseValue = charSpecValueDto.CharSpecValueCd;
            IsDefault = 0;
            ValidFrom = DateOnly.FromDateTime(new DateTime(1900, 1, 1));
            ValidThru = DateOnly.FromDateTime(new DateTime(9000, 12, 31));
            StatusId = 1;
            IsDeleted = 0;
        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int CharSpecUseId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int CharSpecValueId { get; set; }

        [MaxLength(50)]
        public string? UseValue { get; set; }

        public int IsDefault { get; set; }

        public DateOnly ValidFrom { get; set; }

        public DateOnly ValidThru { get; set; }

    }

    public static class CharSpecValueUseExtensions
    {
        public static CharSpecValueUse ToEntity(this CharSpecValueUseDto obj)
        {
            return ECommerceMapper.Mapper.Map<CharSpecValueUseDto, CharSpecValueUse>(obj);
        }

        public static CharSpecValueUseDto ToDto(this CharSpecValueUse obj)
        {
            return ECommerceMapper.Mapper.Map<CharSpecValueUse, CharSpecValueUseDto>(obj);
        }

        public static IEnumerable<CharSpecValueUse> ToEntityList(this IEnumerable<CharSpecValueUseDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<CharSpecValueUseDto>, IEnumerable<CharSpecValueUse>>(obj);
        }

        public static IEnumerable<CharSpecValueUseDto> ToDtoList(this IEnumerable<CharSpecValueUse> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<CharSpecValueUse>, IEnumerable<CharSpecValueUseDto>>(obj);
        }

        public static Task<IEnumerable<CharSpecValueUse>> ToEntityListAsync(
            this Task<IEnumerable<CharSpecValueUseDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<CharSpecValueUseDto>, IEnumerable<CharSpecValueUse>>(obj);
        }

        public static Task<IEnumerable<CharSpecValueUseDto>> ToDtoListAsync(
            this Task<IEnumerable<CharSpecValueUse>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<CharSpecValueUse>, IEnumerable<CharSpecValueUseDto>>(obj);
        }

        public static Task<CharSpecValueUse> ToEntityAsync(this Task<CharSpecValueUseDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<CharSpecValueUseDto, CharSpecValueUse>(obj);
        }

        public static Task<CharSpecValueUseDto> ToDtoAsync(this Task<CharSpecValueUse> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<CharSpecValueUse, CharSpecValueUseDto>(obj);
        }
    }
}