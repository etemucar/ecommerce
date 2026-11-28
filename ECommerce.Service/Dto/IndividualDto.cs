using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using ECommerce.Core.Base;
using ECommerce.Core.Mapper;
using ECommerce.Core.Model;

namespace ECommerce.Service.Dto
{
    public class IndividualDto : DtoBase
    {
        public IndividualDto()
        {

        }

        [Required(ErrorMessage = "Bu alan zorunlu")]
        public int PartyId { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Name { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string LastName { get; set; }

    }

    public static class IndividualExtensions
    {
        public static Individual ToEntity(this IndividualDto obj)
        {
            return ECommerceMapper.Mapper.Map<IndividualDto, Individual>(obj);
        }

        public static IndividualDto ToDto(this Individual obj)
        {
            return ECommerceMapper.Mapper.Map<Individual, IndividualDto>(obj);
        }

        public static IEnumerable<Individual> ToEntityList(this IEnumerable<IndividualDto> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<IndividualDto>, IEnumerable<Individual>>(obj);
        }

        public static IEnumerable<IndividualDto> ToDtoList(this IEnumerable<Individual> obj)
        {
            return ECommerceMapper.Mapper
                .Map<IEnumerable<Individual>, IEnumerable<IndividualDto>>(obj);
        }

        public static Task<IEnumerable<Individual>> ToEntityListAsync(
            this Task<IEnumerable<IndividualDto>> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IEnumerable<IndividualDto>, IEnumerable<Individual>>(obj);
        }

        public static Task<IEnumerable<IndividualDto>> ToDtoListAsync(
            this Task<IEnumerable<Individual>> obj)
        {
            return ECommerceMapper.Mapper
                .MapAsync<IEnumerable<Individual>, IEnumerable<IndividualDto>>(obj);
        }

        public static Task<Individual> ToEntityAsync(this Task<IndividualDto> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<IndividualDto, Individual>(obj);
        }

        public static Task<IndividualDto> ToDtoAsync(this Task<Individual> obj)
        {
            return ECommerceMapper.Mapper.MapAsync<Individual, IndividualDto>(obj);
        }
    }
}