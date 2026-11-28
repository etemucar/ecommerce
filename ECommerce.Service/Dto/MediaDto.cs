using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class MediaDto : DtoBase
    {
        public MediaDto()
        {

        }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string MediaTypeCd { get; set; }

        [MaxLength(250)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Url { get; set; }

        [MaxLength(250)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Title { get; set; }

        [MaxLength(250)]
        public string? Description { get; set; }

        [MaxLength(250)]
        public string? OriginalFileName { get; set; }

        [MaxLength(5)]
        public string? FileExtention { get; set; }

        public string? Hash { get; set; }

        public ulong PHash { get; set; }

        public string LanguageCd { get; set; }

    }

    public static class MediaExtensions
    {
        public static Media ToEntity(this MediaDto obj)
        {
            return ECommerceMapper.Mapper.Map<MediaDto, Media>(obj);
        }

        public static MediaDto ToDto(this Media obj)
        {
            return ECommerceMapper.Mapper.Map<Media, MediaDto>(obj);
        }

        public static IEnumerable<Media> ToEntityList(this IEnumerable<MediaDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<MediaDto>, IEnumerable<Media>>(obj);
        }

        public static IEnumerable<MediaDto> ToDtoList(this IEnumerable<Media> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<Media>, IEnumerable<MediaDto>>(obj);
        }

        public static Task<IEnumerable<Media>> ToEntityListAsync(
            this Task<IEnumerable<MediaDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<MediaDto>, IEnumerable<Media>>(obj);
        }

        public static Task<IEnumerable<MediaDto>> ToDtoListAsync(
            this Task<IEnumerable<Media>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<Media>, IEnumerable<MediaDto>>(obj);
        }

        public static Task<Media> ToEntityAsync(this Task<MediaDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<MediaDto, Media>(obj);
        }

        public static Task<MediaDto> ToDtoAsync(this Task<Media> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<Media, MediaDto>(obj);
        }
    }
}