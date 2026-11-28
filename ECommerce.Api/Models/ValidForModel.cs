using System.ComponentModel.DataAnnotations;
using ECommerce.Service.Dto;
using Newtonsoft.Json;

namespace ECommerce.Api.Models
{
    public class ValidForModel
    {

        [JsonProperty("startDateTime")]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public DateTime StartDateTime { get; set; } = DateOnly.MinValue.ToDateTime(TimeOnly.Parse("00:00 PM"));

        [JsonProperty("endDateTime")]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public DateTime EndDateTime { get; set; } = DateOnly.MaxValue.ToDateTime(TimeOnly.Parse("00:00 PM"));


        public ValidForModel()
        {
        }
    }
}