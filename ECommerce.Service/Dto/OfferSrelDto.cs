using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class OfferSrelDto : DtoBase
    {
        public OfferSrelDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int OfferFromId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int OfferToId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string OfferSrelTypeCd { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public DateOnly ValidFrom { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public DateOnly ValidThru { get; set; }           

    }

    public static class OfferSrelExtensions
    {
        public static OfferSrel ToEntity(this OfferSrelDto obj)
        {
            return ECommerceMapper.Mapper.Map<OfferSrelDto, OfferSrel>(obj);
        }

        public static OfferSrelDto ToDto(this OfferSrel obj)
        {
            return ECommerceMapper.Mapper.Map<OfferSrel, OfferSrelDto>(obj);
        }

        public static IEnumerable<OfferSrel> ToEntityList(this IEnumerable<OfferSrelDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<OfferSrelDto>, IEnumerable<OfferSrel>>(obj);
        }

        public static IEnumerable<OfferSrelDto> ToDtoList(this IEnumerable<OfferSrel> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<OfferSrel>, IEnumerable<OfferSrelDto>>(obj);
        }

        public static Task<IEnumerable<OfferSrel>> ToEntityListAsync(
            this Task<IEnumerable<OfferSrelDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<OfferSrelDto>, IEnumerable<OfferSrel>>(obj);
        }

        public static Task<IEnumerable<OfferSrelDto>> ToDtoListAsync(
            this Task<IEnumerable<OfferSrel>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<OfferSrel>, IEnumerable<OfferSrelDto>>(obj);
        }

        public static Task<OfferSrel> ToEntityAsync(this Task<OfferSrelDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<OfferSrelDto, OfferSrel>(obj);
        }

        public static Task<OfferSrelDto> ToDtoAsync(this Task<OfferSrel> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<OfferSrel, OfferSrelDto>(obj);
        }
    }
}