using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class BusinessInterItemDto : DtoBase
    {
        public BusinessInterItemDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int BusinessInterId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string EntityType { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int EntityId { get; set; }
        
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Role { get; set; } //CREATED	/ UPDATED / DELETED / MAIN_SUBJECT / RELATED / ADDED / REMOVED / NO_CHANGE
        

    }

    public static class BusinessInterItemExtensions
    {
        public static BusinessInterItem ToEntity(this BusinessInterItemDto obj)
        {
            return ECommerceMapper.Mapper.Map<BusinessInterItemDto, BusinessInterItem>(obj);
        }

        public static BusinessInterItemDto ToDto(this BusinessInterItem obj)
        {
            return ECommerceMapper.Mapper.Map<BusinessInterItem, BusinessInterItemDto>(obj);
        }

        public static IEnumerable<BusinessInterItem> ToEntityList(this IEnumerable<BusinessInterItemDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<BusinessInterItemDto>, IEnumerable<BusinessInterItem>>(obj);
        }

        public static IEnumerable<BusinessInterItemDto> ToDtoList(this IEnumerable<BusinessInterItem> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<BusinessInterItem>, IEnumerable<BusinessInterItemDto>>(obj);
        }

        public static Task<IEnumerable<BusinessInterItem>> ToEntityListAsync(
            this Task<IEnumerable<BusinessInterItemDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<BusinessInterItemDto>, IEnumerable<BusinessInterItem>>(obj);
        }

        public static Task<IEnumerable<BusinessInterItemDto>> ToDtoListAsync(
            this Task<IEnumerable<BusinessInterItem>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<BusinessInterItem>, IEnumerable<BusinessInterItemDto>>(obj);
        }

        public static Task<BusinessInterItem> ToEntityAsync(this Task<BusinessInterItemDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<BusinessInterItemDto, BusinessInterItem>(obj);
        }

        public static Task<BusinessInterItemDto> ToDtoAsync(this Task<BusinessInterItem> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<BusinessInterItem, BusinessInterItemDto>(obj);
        }
    }
}