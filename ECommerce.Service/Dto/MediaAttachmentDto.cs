using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class MediaAttachmentDto : DtoBase
    {
        public MediaAttachmentDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int MediaId { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string EntityType { get; set; } //Product / Offer / Party

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int EntityId { get; set; }

        public int Priority { get; set; }

        public int IsDefault { get; set; }

        public string? MetaData { get; set; }

        public DateOnly ValidFrom { get; set; }
        
        public DateOnly ValidThru { get; set; }

    }

    public static class MediaAttachmentExtensions
    {
        public static MediaAttachment ToEntity(this MediaAttachmentDto obj)
        {
            return ECommerceMapper.Mapper.Map<MediaAttachmentDto, MediaAttachment>(obj);
        }

        public static MediaAttachmentDto ToDto(this MediaAttachment obj)
        {
            return ECommerceMapper.Mapper.Map<MediaAttachment, MediaAttachmentDto>(obj);
        }

        public static IEnumerable<MediaAttachment> ToEntityList(this IEnumerable<MediaAttachmentDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<MediaAttachmentDto>, IEnumerable<MediaAttachment>>(obj);
        }

        public static IEnumerable<MediaAttachmentDto> ToDtoList(this IEnumerable<MediaAttachment> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<MediaAttachment>, IEnumerable<MediaAttachmentDto>>(obj);
        }

        public static Task<IEnumerable<MediaAttachment>> ToEntityListAsync(
            this Task<IEnumerable<MediaAttachmentDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<MediaAttachmentDto>, IEnumerable<MediaAttachment>>(obj);
        }

        public static Task<IEnumerable<MediaAttachmentDto>> ToDtoListAsync(
            this Task<IEnumerable<MediaAttachment>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<MediaAttachment>, IEnumerable<MediaAttachmentDto>>(obj);
        }

        public static Task<MediaAttachment> ToEntityAsync(this Task<MediaAttachmentDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<MediaAttachmentDto, MediaAttachment>(obj);
        }

        public static Task<MediaAttachmentDto> ToDtoAsync(this Task<MediaAttachment> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<MediaAttachment, MediaAttachmentDto>(obj);
        }
    }
}