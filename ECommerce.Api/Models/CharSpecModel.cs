using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Net.Mail;
using ECommerce.Service.Dto;
using Microsoft.AspNetCore.RateLimiting;

namespace ECommerce.Api.Models
{
    public class CharSpecModel
    {
        public string CharSpecCd { get; set; }
        public string CharSpecCategoryCd { get; set; } //Product / Offer / Party
        public string CharSpecDataTypeCd { get; set; } //string / number / enum / bool / range
        public string CharSpecTypeCd { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int MinCardinality { get; set; }
        public int MaxCardinality { get; set; }
        public IList<CharSpecValueDto> CharSpecValueDtos { get; set; }

        public CharSpecModel()
        {
            CharSpecValueDtos = new List<CharSpecValueDto>();
        }

        public CharSpecDto CopyToDto()
        {
            CharSpecDto entity = new CharSpecDto();
            entity.CharSpecCd = CharSpecCd;
            entity.CharSpecCategoryCd = CharSpecCategoryCd;
            entity.CharSpecDataTypeCd = CharSpecDataTypeCd;
            entity.CharSpecTypeCd = CharSpecTypeCd;
            entity.Name = Name;
            entity.Description = Description;
            entity.MinCardinality = MinCardinality;
            entity.MaxCardinality = MaxCardinality;
            return entity;
        }
    }
}