using ECommerce.Core.Base;


namespace ECommerce.Core.Model {

    public class AllSpecs
    {
        public string CharSpecCd { get; set; }
        public string CharSpecValueCd { get; set; }
        public string UseValue { get; set; }
        public DateOnly ValidFrom { get; set; }
        public DateOnly ValidThru { get; set; }
    }
}
