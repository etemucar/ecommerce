using ECommerce.Core.Base;

namespace ECommerce.Core.Model
{
    public class ProductSpec : ModelBase
    {
        public int OrganizationId { get; set; }
        public string ProductSpecCd { get; set; }
        public string? ProductNumber { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string ProductSpecTypeCd { get; set; } //Physical / Digital
        public string Brand { get; set; } // "Cisco", "Huawei", "Turkcell", "YourCompany" vs.
        public int IsBundle { get; set; } = 0;      // bu spec bir bundle mı? (örneğin NGFW + IPS + URL Filtering)
        public string Version { get; set; } = "1.0";
        public int AppliedBillingRateSpecId { get; set; }

        public virtual Organization Organization { get; set; }
        public virtual ICollection<Offer> Offers { get; set; }
        public virtual ICollection<ProductCategoryProductSpecRel> ProductCategoryProductSpecRels { get; set; }
        public virtual ICollection<InventoryStock> InventoryStocks { get; set; }
        public virtual ICollection<ProductSpecVolume> ProductSpecVolumes { get; set; }

    }

}

               
