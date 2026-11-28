using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class OfferDto : DtoBase
    {
        public OfferDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int OrganizationId { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string OfferCd { get; set; }

        [MaxLength(250)]
        public string? Description { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string OfferTypeCd { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int? ProductSpecId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public DateOnly ValidFrom { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public DateOnly ValidThru { get; set; }

    }

    public static class OfferExtensions
    {
        public static Offer ToEntity(this OfferDto obj)
        {
            return ECommerceMapper.Mapper.Map<OfferDto, Offer>(obj);
        }

        public static OfferDto ToDto(this Offer obj)
        {
            return ECommerceMapper.Mapper.Map<Offer, OfferDto>(obj);
        }

        public static IEnumerable<Offer> ToEntityList(this IEnumerable<OfferDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<OfferDto>, IEnumerable<Offer>>(obj);
        }

        public static IEnumerable<OfferDto> ToDtoList(this IEnumerable<Offer> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<Offer>, IEnumerable<OfferDto>>(obj);
        }

        public static Task<IEnumerable<Offer>> ToEntityListAsync(
            this Task<IEnumerable<OfferDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<OfferDto>, IEnumerable<Offer>>(obj);
        }

        public static Task<IEnumerable<OfferDto>> ToDtoListAsync(
            this Task<IEnumerable<Offer>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<Offer>, IEnumerable<OfferDto>>(obj);
        }

        public static Task<Offer> ToEntityAsync(this Task<OfferDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<OfferDto, Offer>(obj);
        }

        public static Task<OfferDto> ToDtoAsync(this Task<Offer> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<Offer, OfferDto>(obj);
        }
    }
}