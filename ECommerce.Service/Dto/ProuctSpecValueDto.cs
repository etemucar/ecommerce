using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class ProductSpecVolumeDto : DtoBase
    {
        public ProductSpecVolumeDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int ProductSpecId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int Value { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string UnitTypeCd { get; set; } //Litre, Mililitre, Kg, Gr

        public int StId { get; set; }

        public int LogicalDeleteKey { get; set; }
    }

    public static class ProductSpecVolumeExtensions
    {
        public static ProductSpecVolume ToEntity(this ProductSpecVolumeDto obj)
        {
            return ECommerceMapper.Mapper.Map<ProductSpecVolumeDto, ProductSpecVolume>(obj);
        }

        public static ProductSpecVolumeDto ToDto(this ProductSpecVolume obj)
        {
            return ECommerceMapper.Mapper.Map<ProductSpecVolume, ProductSpecVolumeDto>(obj);
        }

        public static IEnumerable<ProductSpecVolume> ToEntityList(this IEnumerable<ProductSpecVolumeDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<ProductSpecVolumeDto>, IEnumerable<ProductSpecVolume>>(obj);
        }

        public static IEnumerable<ProductSpecVolumeDto> ToDtoList(this IEnumerable<ProductSpecVolume> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<ProductSpecVolume>, IEnumerable<ProductSpecVolumeDto>>(obj);
        }

        public static Task<IEnumerable<ProductSpecVolume>> ToEntityListAsync(
            this Task<IEnumerable<ProductSpecVolumeDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<ProductSpecVolumeDto>, IEnumerable<ProductSpecVolume>>(obj);
        }

        public static Task<IEnumerable<ProductSpecVolumeDto>> ToDtoListAsync(
            this Task<IEnumerable<ProductSpecVolume>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<ProductSpecVolume>, IEnumerable<ProductSpecVolumeDto>>(obj);
        }

        public static Task<ProductSpecVolume> ToEntityAsync(this Task<ProductSpecVolumeDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<ProductSpecVolumeDto, ProductSpecVolume>(obj);
        }

        public static Task<ProductSpecVolumeDto> ToDtoAsync(this Task<ProductSpecVolume> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<ProductSpecVolume, ProductSpecVolumeDto>(obj);
        }
    }
}