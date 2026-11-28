using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class OfferCategoryDto : DtoBase
    {
        public OfferCategoryDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int OrganizationId { get; set; }

        public int? ParentId { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string OfferCategoryCd { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Name { get; set; }

        [MaxLength(50)]
        public string? Description { get; set; }

    }

    public static class OfferCategoryExtensions
    {
        public static OfferCategory ToEntity(this OfferCategoryDto obj)
        {
            return ECommerceMapper.Mapper.Map<OfferCategoryDto, OfferCategory>(obj);
        }

        public static OfferCategoryDto ToDto(this OfferCategory obj)
        {
            return ECommerceMapper.Mapper.Map<OfferCategory, OfferCategoryDto>(obj);
        }

        public static IEnumerable<OfferCategory> ToEntityList(this IEnumerable<OfferCategoryDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<OfferCategoryDto>, IEnumerable<OfferCategory>>(obj);
        }

        public static IEnumerable<OfferCategoryDto> ToDtoList(this IEnumerable<OfferCategory> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<OfferCategory>, IEnumerable<OfferCategoryDto>>(obj);
        }

        public static Task<IEnumerable<OfferCategory>> ToEntityListAsync(
            this Task<IEnumerable<OfferCategoryDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<OfferCategoryDto>, IEnumerable<OfferCategory>>(obj);
        }

        public static Task<IEnumerable<OfferCategoryDto>> ToDtoListAsync(
            this Task<IEnumerable<OfferCategory>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<OfferCategory>, IEnumerable<OfferCategoryDto>>(obj);
        }

        public static Task<OfferCategory> ToEntityAsync(this Task<OfferCategoryDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<OfferCategoryDto, OfferCategory>(obj);
        }

        public static Task<OfferCategoryDto> ToDtoAsync(this Task<OfferCategory> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<OfferCategory, OfferCategoryDto>(obj);
        }
    }
}