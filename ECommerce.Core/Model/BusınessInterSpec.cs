using ECommerce.Core.Base;

namespace ECommerce.Core.Model
{
    public class BusinessInterSpec : ModelBase
    {
        public int OrganizationId { get; set; }
        public string BusinessInterSpecCd { get; set; }
        public string BusinessInterSpecTypeCd { get; set; }  //Commitment / Order
        public string Name { get; set; }
        public string? Description { get; set; }
        public DateOnly ValidFrom { get; set; }
        public DateOnly ValidThru { get; set; }

        public virtual Organization Organization { get; set; }
        public virtual ICollection<BusinessInter> BusinessInters { get; set; }
        public virtual ICollection<BusinessInterItemSpec> BusinessInterItemSpecs { get; set; }

    }

}

               
