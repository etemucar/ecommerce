using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class ContentDto : DtoBase
    {
        public ContentDto()
        {

        }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string EntityType { get; set; } //Product / Offer / Party

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int EntityId { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string ContentType { get; set; } //Content / HoeToUse

        [MaxLength(2500)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Text { get; set; } //Product / Offer / Party

        public DateOnly ValidFrom { get; set; }

        public DateOnly ValidThru { get; set; }

        public string LanguageCd { get; set; }

    }

    public static class ContentExtensions
    {
        public static Content ToEntity(this ContentDto obj)
        {
            return ECommerceMapper.Mapper.Map<ContentDto, Content>(obj);
        }

        public static ContentDto ToDto(this Content obj)
        {
            return ECommerceMapper.Mapper.Map<Content, ContentDto>(obj);
        }

        public static IEnumerable<Content> ToEntityList(this IEnumerable<ContentDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<ContentDto>, IEnumerable<Content>>(obj);
        }

        public static IEnumerable<ContentDto> ToDtoList(this IEnumerable<Content> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<Content>, IEnumerable<ContentDto>>(obj);
        }

        public static Task<IEnumerable<Content>> ToEntityListAsync(
            this Task<IEnumerable<ContentDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<ContentDto>, IEnumerable<Content>>(obj);
        }

        public static Task<IEnumerable<ContentDto>> ToDtoListAsync(
            this Task<IEnumerable<Content>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<Content>, IEnumerable<ContentDto>>(obj);
        }

        public static Task<Content> ToEntityAsync(this Task<ContentDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<ContentDto, Content>(obj);
        }

        public static Task<ContentDto> ToDtoAsync(this Task<Content> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<Content, ContentDto>(obj);
        }
    }
}