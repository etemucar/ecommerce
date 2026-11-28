using System.Collections.Generic;
using ECommerce.Core.Base;

namespace ECommerce.Service.Dto.Request
{
    public class ContactMediumCreateRequest : DtoBase
    {
        public bool? Preferred { get; set; }
        public string MediumType { get; set; } = null!; // EmailAddress, TelephoneNumber, PostalAddress

        // TM Forum’da dynamic → Dictionary<string, object> en güvenli yol
        public Dictionary<string, object> Characteristic { get; set; } = new();
    }

    // Update için aynı sınıfı kullanıyoruz (merge-patch’te zaten tüm liste replace edilir)
    public class ContactMediumUpdateRequest : ContactMediumCreateRequest { }
}