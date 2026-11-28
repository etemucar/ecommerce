using ECommerce.Core.Base;

namespace ECommerce.Core.Model
{
    public class Country : ModelBase 
    {
        public int Code { get; set; }
        public string Name { get; set; }
        
        public virtual ICollection<City> Citys { get; set; }
   }
}