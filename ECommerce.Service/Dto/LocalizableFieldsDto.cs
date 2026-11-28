using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class LocalizableFieldsDto : DtoBase
    {
        public LocalizableFieldsDto()
        {

        }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string EntityType { get; set; } //Product / Offer / Party

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string EntityField { get; set; }

    }

    public static class LocalizableFieldsExtensions
    {
        public static LocalizableFields ToEntity(this LocalizableFieldsDto obj)
        {
            return ECommerceMapper.Mapper.Map<LocalizableFieldsDto, LocalizableFields>(obj);
        }

        public static LocalizableFieldsDto ToDto(this LocalizableFields obj)
        {
            return ECommerceMapper.Mapper.Map<LocalizableFields, LocalizableFieldsDto>(obj);
        }

        public static IEnumerable<LocalizableFields> ToEntityList(this IEnumerable<LocalizableFieldsDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<LocalizableFieldsDto>, IEnumerable<LocalizableFields>>(obj);
        }

        public static IEnumerable<LocalizableFieldsDto> ToDtoList(this IEnumerable<LocalizableFields> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<LocalizableFields>, IEnumerable<LocalizableFieldsDto>>(obj);
        }

        public static Task<IEnumerable<LocalizableFields>> ToEntityListAsync(
            this Task<IEnumerable<LocalizableFieldsDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<LocalizableFieldsDto>, IEnumerable<LocalizableFields>>(obj);
        }

        public static Task<IEnumerable<LocalizableFieldsDto>> ToDtoListAsync(
            this Task<IEnumerable<LocalizableFields>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<LocalizableFields>, IEnumerable<LocalizableFieldsDto>>(obj);
        }

        public static Task<LocalizableFields> ToEntityAsync(this Task<LocalizableFieldsDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<LocalizableFieldsDto, LocalizableFields>(obj);
        }

        public static Task<LocalizableFieldsDto> ToDtoAsync(this Task<LocalizableFields> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<LocalizableFields, LocalizableFieldsDto>(obj);
        }
    }
}