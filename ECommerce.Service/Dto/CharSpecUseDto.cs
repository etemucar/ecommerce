using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class CharSpecUseDto : DtoBase
    {
        public CharSpecUseDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int CharSpecId { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string CharSpecUseCd { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string EntityType { get; set; } //Product / Offer / Party

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int EntityId { get; set; }

        public DateOnly ValidFrom { get; set; }
        
        public DateOnly ValidThru { get; set; }

    }

    public static class CharSpecUseExtensions
    {
        public static CharSpecUse ToEntity(this CharSpecUseDto obj)
        {
            return ECommerceMapper.Mapper.Map<CharSpecUseDto, CharSpecUse>(obj);
        }

        public static CharSpecUseDto ToDto(this CharSpecUse obj)
        {
            return ECommerceMapper.Mapper.Map<CharSpecUse, CharSpecUseDto>(obj);
        }

        public static IEnumerable<CharSpecUse> ToEntityList(this IEnumerable<CharSpecUseDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<CharSpecUseDto>, IEnumerable<CharSpecUse>>(obj);
        }

        public static IEnumerable<CharSpecUseDto> ToDtoList(this IEnumerable<CharSpecUse> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<CharSpecUse>, IEnumerable<CharSpecUseDto>>(obj);
        }

        public static Task<IEnumerable<CharSpecUse>> ToEntityListAsync(
            this Task<IEnumerable<CharSpecUseDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<CharSpecUseDto>, IEnumerable<CharSpecUse>>(obj);
        }

        public static Task<IEnumerable<CharSpecUseDto>> ToDtoListAsync(
            this Task<IEnumerable<CharSpecUse>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<CharSpecUse>, IEnumerable<CharSpecUseDto>>(obj);
        }

        public static Task<CharSpecUse> ToEntityAsync(this Task<CharSpecUseDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<CharSpecUseDto, CharSpecUse>(obj);
        }

        public static Task<CharSpecUseDto> ToDtoAsync(this Task<CharSpecUse> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<CharSpecUse, CharSpecUseDto>(obj);
        }
    }
}