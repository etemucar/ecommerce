using System.Collections.Generic;
using ECommerce.Core.Base;

namespace ECommerce.Service.Dto.Request
{
    public class IndividualUpdateRequest : DtoBase
    {
        public string? GivenName { get; set; }              // nullable → sadece değişeni gönder
        public string? FamilyName { get; set; }
        public string? Title { get; set; }
        public string? Nationality { get; set; }
        public string? MaritalStatus { get; set; }

        // ContactMedium tamamen replace edilir (TM Forum standardı)
        public List<ContactMediumUpdateRequest>? ContactMedium { get; set; } = null;
    }
}