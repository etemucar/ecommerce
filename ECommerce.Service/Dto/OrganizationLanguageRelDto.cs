using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class OrganizationLanguageRelDto : DtoBase
    {
        public OrganizationLanguageRelDto()
        {
            
        }

        public int OrganizationId { get; set; }

        public string LanguageCd { get; set; }

    }

    public static class OrganizationLanguageRelExtensions
    {
        public static OrganizationLanguageRel ToEntity(this OrganizationLanguageRelDto obj)
        {
            return ECommerceMapper.Mapper.Map<OrganizationLanguageRelDto, OrganizationLanguageRel>(obj);
        }

        public static OrganizationLanguageRelDto ToDto(this OrganizationLanguageRel obj)
        {
            return ECommerceMapper.Mapper.Map<OrganizationLanguageRel, OrganizationLanguageRelDto>(obj);
        }


        public static IEnumerable<OrganizationLanguageRel> ToEntityList(this IEnumerable<OrganizationLanguageRelDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<OrganizationLanguageRelDto>, IEnumerable<OrganizationLanguageRel>>(obj);
        }

        public static IEnumerable<OrganizationLanguageRelDto> ToDtoList(this IEnumerable<OrganizationLanguageRel> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<OrganizationLanguageRel>, IEnumerable<OrganizationLanguageRelDto>>(obj);
        }

        public static Task<IEnumerable<OrganizationLanguageRel>> ToEntityListAsync(
            this Task<IEnumerable<OrganizationLanguageRelDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<OrganizationLanguageRelDto>, IEnumerable<OrganizationLanguageRel>>(obj);
        }

        public static Task<IEnumerable<OrganizationLanguageRelDto>> ToDtoListAsync(
            this Task<IEnumerable<OrganizationLanguageRel>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<OrganizationLanguageRel>, IEnumerable<OrganizationLanguageRelDto>>(obj);
        }

        public static Task<OrganizationLanguageRel> ToEntityAsync(this Task<OrganizationLanguageRelDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<OrganizationLanguageRelDto, OrganizationLanguageRel>(obj);
        }

        public static Task<OrganizationLanguageRelDto> ToDtoAsync(this Task<OrganizationLanguageRel> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<OrganizationLanguageRel, OrganizationLanguageRelDto>(obj);
        }
    }
}