using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class LanguageDto : DtoBase
    {
        public LanguageDto()
        {

        }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string LanguageCd { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Name { get; set; }

    }

    public static class LanguageExtensions
    {
        public static Language ToEntity(this LanguageDto obj)
        {
            return ECommerceMapper.Mapper.Map<LanguageDto, Language>(obj);
        }

        public static LanguageDto ToDto(this Language obj)
        {
            return ECommerceMapper.Mapper.Map<Language, LanguageDto>(obj);
        }

        public static IEnumerable<Language> ToEntityList(this IEnumerable<LanguageDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<LanguageDto>, IEnumerable<Language>>(obj);
        }

        public static IEnumerable<LanguageDto> ToDtoList(this IEnumerable<Language> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<Language>, IEnumerable<LanguageDto>>(obj);
        }

        public static Task<IEnumerable<Language>> ToEntityListAsync(
            this Task<IEnumerable<LanguageDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<LanguageDto>, IEnumerable<Language>>(obj);
        }

        public static Task<IEnumerable<LanguageDto>> ToDtoListAsync(
            this Task<IEnumerable<Language>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<Language>, IEnumerable<LanguageDto>>(obj);
        }

        public static Task<Language> ToEntityAsync(this Task<LanguageDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<LanguageDto, Language>(obj);
        }

        public static Task<LanguageDto> ToDtoAsync(this Task<Language> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<Language, LanguageDto>(obj);
        }
    }
}