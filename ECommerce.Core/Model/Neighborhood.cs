using ECommerce.Core.Base;

namespace ECommerce.Core.Model
{
    public class Neighborhood : ModelBase
    {


        public int TownId { get; set; }
        public string Name { get; set; }

        public virtual Town Town { get; set; }
        public virtual ICollection<Address>Addresses { get; set; }

    }
}