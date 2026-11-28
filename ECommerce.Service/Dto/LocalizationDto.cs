using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class LocalizationDto : DtoBase
    {
        public LocalizationDto()
        {

        }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string EntityType { get; set; } //Product / Offer / Party

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int EntityId { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string EntityField { get; set; }

        public string LanguageCd { get; set; }

        [MaxLength(250)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Value { get; set; }

    }

    public static class LocalizationExtensions
    {
        public static Localization ToEntity(this LocalizationDto obj)
        {
            return ECommerceMapper.Mapper.Map<LocalizationDto, Localization>(obj);
        }

        public static LocalizationDto ToDto(this Localization obj)
        {
            return ECommerceMapper.Mapper.Map<Localization, LocalizationDto>(obj);
        }

        public static IEnumerable<Localization> ToEntityList(this IEnumerable<LocalizationDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<LocalizationDto>, IEnumerable<Localization>>(obj);
        }

        public static IEnumerable<LocalizationDto> ToDtoList(this IEnumerable<Localization> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<Localization>, IEnumerable<LocalizationDto>>(obj);
        }

        public static Task<IEnumerable<Localization>> ToEntityListAsync(
            this Task<IEnumerable<LocalizationDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<LocalizationDto>, IEnumerable<Localization>>(obj);
        }

        public static Task<IEnumerable<LocalizationDto>> ToDtoListAsync(
            this Task<IEnumerable<Localization>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<Localization>, IEnumerable<LocalizationDto>>(obj);
        }

        public static Task<Localization> ToEntityAsync(this Task<LocalizationDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<LocalizationDto, Localization>(obj);
        }

        public static Task<LocalizationDto> ToDtoAsync(this Task<Localization> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<Localization, LocalizationDto>(obj);
        }
    }
}