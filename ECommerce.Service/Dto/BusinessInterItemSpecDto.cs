using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class BusinessInterItemSpecDto : DtoBase
    {
        public BusinessInterItemSpecDto()
        {

        }

        public string BusinessInterItemSpecCd { get; set; }

        public int BusinessInterSpecId { get; set; }

        public int ParentId { get; set; }

        public string BusinessInterItemSpecTypeCd { get; set; }  //Commitment_Item / Order_Item

        public string Name { get; set; }

        public string? Description { get; set; }

        public int AppliedBillingRateSpecId { get; set; }

        public DateOnly ValidFrom { get; set; }

        public DateOnly ValidThru { get; set; }
    }

    public static class BusinessInterItemSpecExtensions
    {
        public static BusinessInterItemSpec ToEntity(this BusinessInterItemSpecDto obj)
        {
            return ECommerceMapper.Mapper.Map<BusinessInterItemSpecDto, BusinessInterItemSpec>(obj);
        }

        public static BusinessInterItemSpecDto ToDto(this BusinessInterItemSpec obj)
        {
            return ECommerceMapper.Mapper.Map<BusinessInterItemSpec, BusinessInterItemSpecDto>(obj);
        }

        public static IEnumerable<BusinessInterItemSpec> ToEntityList(this IEnumerable<BusinessInterItemSpecDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<BusinessInterItemSpecDto>, IEnumerable<BusinessInterItemSpec>>(obj);
        }

        public static IEnumerable<BusinessInterItemSpecDto> ToDtoList(this IEnumerable<BusinessInterItemSpec> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<BusinessInterItemSpec>, IEnumerable<BusinessInterItemSpecDto>>(obj);
        }

        public static Task<IEnumerable<BusinessInterItemSpec>> ToEntityListAsync(
            this Task<IEnumerable<BusinessInterItemSpecDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<BusinessInterItemSpecDto>, IEnumerable<BusinessInterItemSpec>>(obj);
        }

        public static Task<IEnumerable<BusinessInterItemSpecDto>> ToDtoListAsync(
            this Task<IEnumerable<BusinessInterItemSpec>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<BusinessInterItemSpec>, IEnumerable<BusinessInterItemSpecDto>>(obj);
        }

        public static Task<BusinessInterItemSpec> ToEntityAsync(this Task<BusinessInterItemSpecDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<BusinessInterItemSpecDto, BusinessInterItemSpec>(obj);
        }

        public static Task<BusinessInterItemSpecDto> ToDtoAsync(this Task<BusinessInterItemSpec> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<BusinessInterItemSpec, BusinessInterItemSpecDto>(obj);
        }
    }
}