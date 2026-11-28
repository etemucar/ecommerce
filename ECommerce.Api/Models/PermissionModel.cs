using System.ComponentModel.DataAnnotations;
using ECommerce.Service.Dto;

namespace ECommerce.Api.Models
{
    public class PermissionModel
    {
        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string PermissionName { get; set; }
        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Function { get; set; }
        [MaxLength(50)]
        [Required(ErrorMessage = "Bu alan zorunlu")]
        public string Route { get; set; }

        public PermissionDto CopyToPermissionDto()
        {
            PermissionDto entityDto = new PermissionDto();
            entityDto.PermissionName = PermissionName;
            entityDto.Function = Function;
            entityDto.Route = Route;
            return entityDto;
        } 
    }
}