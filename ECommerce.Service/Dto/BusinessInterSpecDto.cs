using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class BusinessInterSpecDto : DtoBase
    {
        public BusinessInterSpecDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int OrganizationId { get; set; }

        public string BusinessInterSpecCd { get; set; }

        public string BusinessInterSpecTypeCd { get; set; }  //Commitment / Order

        public string Name { get; set; }

        public string? Description { get; set; }

        public DateOnly ValidFrom { get; set; }

        public DateOnly ValidThru { get; set; }
    }

    public static class BusinessInterSpecExtensions
    {
        public static BusinessInterSpec ToEntity(this BusinessInterSpecDto obj)
        {
            return ECommerceMapper.Mapper.Map<BusinessInterSpecDto, BusinessInterSpec>(obj);
        }

        public static BusinessInterSpecDto ToDto(this BusinessInterSpec obj)
        {
            return ECommerceMapper.Mapper.Map<BusinessInterSpec, BusinessInterSpecDto>(obj);
        }

        public static IEnumerable<BusinessInterSpec> ToEntityList(this IEnumerable<BusinessInterSpecDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<BusinessInterSpecDto>, IEnumerable<BusinessInterSpec>>(obj);
        }

        public static IEnumerable<BusinessInterSpecDto> ToDtoList(this IEnumerable<BusinessInterSpec> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<BusinessInterSpec>, IEnumerable<BusinessInterSpecDto>>(obj);
        }

        public static Task<IEnumerable<BusinessInterSpec>> ToEntityListAsync(
            this Task<IEnumerable<BusinessInterSpecDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<BusinessInterSpecDto>, IEnumerable<BusinessInterSpec>>(obj);
        }

        public static Task<IEnumerable<BusinessInterSpecDto>> ToDtoListAsync(
            this Task<IEnumerable<BusinessInterSpec>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<BusinessInterSpec>, IEnumerable<BusinessInterSpecDto>>(obj);
        }

        public static Task<BusinessInterSpec> ToEntityAsync(this Task<BusinessInterSpecDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<BusinessInterSpecDto, BusinessInterSpec>(obj);
        }

        public static Task<BusinessInterSpecDto> ToDtoAsync(this Task<BusinessInterSpec> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<BusinessInterSpec, BusinessInterSpecDto>(obj);
        }
    }
}