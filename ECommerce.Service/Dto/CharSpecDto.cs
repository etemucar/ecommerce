using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class CharSpecDto : DtoBase
    {
        public CharSpecDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int OrganizationId { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string CharSpecCd { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string CharSpecCategoryCd { get; set; } //Product / Offer / Party

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string CharSpecDataTypeCd { get; set; } //string / number / enum / bool / range

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string CharSpecTypeCd { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Name { get; set; }

        [MaxLength(250)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string? Description { get; set; }

        public int MinCardinality { get; set; }

        public int MaxCardinality { get; set; }
    }

    public static class CharSpecExtensions
    {
        public static CharSpec ToEntity(this CharSpecDto obj)
        {
            return ECommerceMapper.Mapper.Map<CharSpecDto, CharSpec>(obj);
        }

        public static CharSpecDto ToDto(this CharSpec obj)
        {
            return ECommerceMapper.Mapper.Map<CharSpec, CharSpecDto>(obj);
        }

        public static IEnumerable<CharSpec> ToEntityList(this IEnumerable<CharSpecDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<CharSpecDto>, IEnumerable<CharSpec>>(obj);
        }

        public static IEnumerable<CharSpecDto> ToDtoList(this IEnumerable<CharSpec> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<CharSpec>, IEnumerable<CharSpecDto>>(obj);
        }

        public static Task<IEnumerable<CharSpec>> ToEntityListAsync(
            this Task<IEnumerable<CharSpecDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<CharSpecDto>, IEnumerable<CharSpec>>(obj);
        }

        public static Task<IEnumerable<CharSpecDto>> ToDtoListAsync(
            this Task<IEnumerable<CharSpec>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<CharSpec>, IEnumerable<CharSpecDto>>(obj);
        }

        public static Task<CharSpec> ToEntityAsync(this Task<CharSpecDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<CharSpecDto, CharSpec>(obj);
        }

        public static Task<CharSpecDto> ToDtoAsync(this Task<CharSpec> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<CharSpec, CharSpecDto>(obj);
        }
    }
}