using ECommerce.Core.Base;

namespace ECommerce.Service.Dto.Request
{
    public class BundledProductSpecificationRefCreateRequest : DtoBase
    {
        public string Id { get; set; } 

        public string LifecycleStatus { get; set; } = "Active";
    }
}