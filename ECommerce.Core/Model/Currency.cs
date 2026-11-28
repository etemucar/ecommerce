using ECommerce.Core.Base;

namespace ECommerce.Core.Model {
    public class Currency : ModelBase
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string? HtmlEntity { get; set; }
        public string? FontArial { get; set; }
        public string? FontCode2000 { get; set; }
        public string? UnicodeDecimal { get; set; }
        public string? UnicodeHex { get; set; }
        public string? InLeft { get; set; }
        public string? DecimalPlaces { get; set; }
        public string? DecimalSeparator { get; set; }
        public string? ThousandSeparator { get; set; }

    }
}
