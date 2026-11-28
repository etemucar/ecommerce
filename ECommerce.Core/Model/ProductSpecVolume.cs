using ECommerce.Core.Base;

namespace ECommerce.Core.Model
{
    public class ProductSpecVolume : ModelBase
    {
        public int ProductSpecId { get; set; }
        public int Value { get; set; }
        public string UnitTypeCd { get; set; } //Litre, Mililitre, Kg, Gr

        public virtual ProductSpec ProductSpec { get; set; }

    }

}

               
