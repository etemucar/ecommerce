using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class BusinessInterDto : DtoBase
    {
        public BusinessInterDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int OrganizationId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int PartyId { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int PartyRoleId { get; set; }

        public int? ParentId { get; set; }

        public int? BusinessInterSpecId { get; set; } //Sale

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int BusinessInterTypeCd { get; set; } //Sale

        public string? Subject { get; set; }

        public string? Description { get; set; }

        public string Priority { get; set; } //LOW / MEDIUM / HIGH / CRITICAL

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public DateOnly StartDate { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public DateOnly DueDate { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public DateOnly CompleteDate { get; set; }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int SaleChannelId { get; set; }

        public int? AssignedToPartyId { get; set; }

        public int? AssignedToTeamId { get; set; }

    }

    public static class BusinessInterExtensions
    {
        public static BusinessInter ToEntity(this BusinessInterDto obj)
        {
            return ECommerceMapper.Mapper.Map<BusinessInterDto, BusinessInter>(obj);
        }

        public static BusinessInterDto ToDto(this BusinessInter obj)
        {
            return ECommerceMapper.Mapper.Map<BusinessInter, BusinessInterDto>(obj);
        }

        public static IEnumerable<BusinessInter> ToEntityList(this IEnumerable<BusinessInterDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<BusinessInterDto>, IEnumerable<BusinessInter>>(obj);
        }

        public static IEnumerable<BusinessInterDto> ToDtoList(this IEnumerable<BusinessInter> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<BusinessInter>, IEnumerable<BusinessInterDto>>(obj);
        }

        public static Task<IEnumerable<BusinessInter>> ToEntityListAsync(
            this Task<IEnumerable<BusinessInterDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<BusinessInterDto>, IEnumerable<BusinessInter>>(obj);
        }

        public static Task<IEnumerable<BusinessInterDto>> ToDtoListAsync(
            this Task<IEnumerable<BusinessInter>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<BusinessInter>, IEnumerable<BusinessInterDto>>(obj);
        }

        public static Task<BusinessInter> ToEntityAsync(this Task<BusinessInterDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<BusinessInterDto, BusinessInter>(obj);
        }

        public static Task<BusinessInterDto> ToDtoAsync(this Task<BusinessInter> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<BusinessInter, BusinessInterDto>(obj);
        }
    }
}