using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Net.Mail;
using ECommerce.Service.Dto;

namespace ECommerce.Api.Models
{
    public class MediaModel
    {

        [MaxLength(250)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Title { get; set; }

        [MaxLength(250)]
        public string? Description { get; set; }

        public string? LanguageCd { get; set; }
    }

}