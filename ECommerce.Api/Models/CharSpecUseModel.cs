using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Net.Mail;
using ECommerce.Service.Dto;

namespace ECommerce.Api.Models
{
    public class CharSpecUseModel
    {
        public int CharSpecId { get; set; }
        public string CharSpecUseCd { get; set; }
        public string EntityType { get; set; } //Product / Offer / Party
        public int EntityId { get; set; }
        public DateOnly ValidFrom { get; set; }
        public DateOnly ValidThru { get; set; }
        public IList<CharSpecValueDto> CharSpecValueDtos { get; set; }

        public CharSpecUseModel()
        {
            CharSpecValueDtos = new List<CharSpecValueDto>();
        }

        public CharSpecUseDto CopyToDto()
        {
            CharSpecUseDto entity = new CharSpecUseDto();
            entity.CharSpecId = CharSpecId;
            entity.CharSpecUseCd = CharSpecUseCd;
            entity.EntityType = EntityType;
            entity.EntityId = EntityId;
            entity.ValidFrom = ValidFrom;
            entity.ValidThru = ValidThru;
            return entity;
        }
    }
}