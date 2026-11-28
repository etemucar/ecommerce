using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class PlaceDto : DtoBase
    {
        public PlaceDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int OrganizationId { get; set; }
        
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int ParentId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string PlaceTypeCd { get; set; }  //Depo / Raf

        [Required(ErrorMessage = "Bu alan zorunlu")]
        [MaxLength(50)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        [MaxLength(250)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public DateOnly ValidFrom { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public DateOnly ValidThru { get; set; }        

    }

    public static class PlaceExtensions
    {
        public static Place ToEntity(this PlaceDto obj)
        {
            return ECommerceMapper.Mapper.Map<PlaceDto, Place>(obj);
        }

        public static PlaceDto ToDto(this Place obj)
        {
            return ECommerceMapper.Mapper.Map<Place, PlaceDto>(obj);
        }

        public static IEnumerable<Place> ToEntityList(this IEnumerable<PlaceDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<PlaceDto>, IEnumerable<Place>>(obj);
        }

        public static IEnumerable<PlaceDto> ToDtoList(this IEnumerable<Place> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<Place>, IEnumerable<PlaceDto>>(obj);
        }

        public static Task<IEnumerable<Place>> ToEntityListAsync(
            this Task<IEnumerable<PlaceDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<PlaceDto>, IEnumerable<Place>>(obj);
        }

        public static Task<IEnumerable<PlaceDto>> ToDtoListAsync(
            this Task<IEnumerable<Place>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<Place>, IEnumerable<PlaceDto>>(obj);
        }

        public static Task<Place> ToEntityAsync(this Task<PlaceDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<PlaceDto, Place>(obj);
        }

        public static Task<PlaceDto> ToDtoAsync(this Task<Place> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<Place, PlaceDto>(obj);
        }
    }
}