using ECommerce.Core.Base;

namespace ECommerce.Core.Model {
    public class PlaceOfferRel : ModelBase
    {
        public int PlaceId { get; set; }
        public int OfferId { get; set; }
        public int OfferStock { get; set; }

        public virtual Place Place { get; set; }
        public virtual Offer Offer { get; set; }

        public PlaceOfferRel()
        {

        }
    }
}
