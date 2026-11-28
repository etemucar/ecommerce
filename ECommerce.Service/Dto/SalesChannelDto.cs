using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class SalesChannelDto : DtoBase
    {
        public SalesChannelDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int OrganizationId { get; set; }

        public int? ParentId { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string SalesChannelCd { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string SalesChannelTypeCd { get; set; }        

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Name { get; set; }

        [MaxLength(250)]
        public string? Description { get; set; }

        public int StId { get; set; }

        public int LogicalDeleteKey { get; set; }
    }

    public static class SalesChannelExtensions
    {
        public static SalesChannel ToEntity(this SalesChannelDto obj)
        {
            return ECommerceMapper.Mapper.Map<SalesChannelDto, SalesChannel>(obj);
        }

        public static SalesChannelDto ToDto(this SalesChannel obj)
        {
            return ECommerceMapper.Mapper.Map<SalesChannel, SalesChannelDto>(obj);
        }

        public static IEnumerable<SalesChannel> ToEntityList(this IEnumerable<SalesChannelDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<SalesChannelDto>, IEnumerable<SalesChannel>>(obj);
        }

        public static IEnumerable<SalesChannelDto> ToDtoList(this IEnumerable<SalesChannel> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<SalesChannel>, IEnumerable<SalesChannelDto>>(obj);
        }

        public static Task<IEnumerable<SalesChannel>> ToEntityListAsync(
            this Task<IEnumerable<SalesChannelDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<SalesChannelDto>, IEnumerable<SalesChannel>>(obj);
        }

        public static Task<IEnumerable<SalesChannelDto>> ToDtoListAsync(
            this Task<IEnumerable<SalesChannel>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<SalesChannel>, IEnumerable<SalesChannelDto>>(obj);
        }

        public static Task<SalesChannel> ToEntityAsync(this Task<SalesChannelDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<SalesChannelDto, SalesChannel>(obj);
        }

        public static Task<SalesChannelDto> ToDtoAsync(this Task<SalesChannel> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<SalesChannel, SalesChannelDto>(obj);
        }
    }
}