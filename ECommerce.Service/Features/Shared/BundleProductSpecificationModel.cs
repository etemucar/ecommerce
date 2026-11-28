namespace ECommerce.Service.Features.Shared
{
    public class BundledProductSpecificationModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string LifecycleStatus { get; set; } = "Active";
    }
}