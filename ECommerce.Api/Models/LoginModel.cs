using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.Models
{
    public class LoginModel
    {
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string EMail { get; set;}
        
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Password { get; set; }
    }
}