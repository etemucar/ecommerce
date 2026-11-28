using ECommerce.Core.Base;

namespace ECommerce.Core.Model
{
    public class BusinessInterItemSpec : ModelBase
    {

        public string BusinessInterItemSpecCd { get; set; }
        public int BusinessInterSpecId { get; set; }
        public int ParentId { get; set; }
        public string BusinessInterItemSpecTypeCd { get; set; }  //Commitment_Item / Order_Item
        public string Name { get; set; }
        public string? Description { get; set; }
        public int AppliedBillingRateSpecId { get; set; }
        public DateOnly ValidFrom { get; set; }
        public DateOnly ValidThru { get; set; }

        public virtual BusinessInterSpec BusinessInterSpec { get; set; }

    }

}

               
