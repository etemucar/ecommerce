using ECommerce.Core.Base;

namespace ECommerce.Core.Model
{
    public class ProductCategoryProductSpecRel : ModelBase
    {
        public int ProductCategoryId { get; set; }
        public int ProductSpecId { get; set; }
        public int Priority { get; set; }
        public int IsDefault { get; set; }

        public virtual ProductCategory ProductCategory { get; set; }
        public virtual ProductSpec ProductSpec { get; set; }

    }

}

               
