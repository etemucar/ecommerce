using System.Collections.Generic;
using ECommerce.Core.Base;

namespace ECommerce.Service.Dto.Request
{
    public class IndividualCreateRequest : DtoBase
    {
        public string GivenName { get; set; }               // TM Forum: givenName → bizim Name
        public string FamilyName { get; set; }              // TM Forum: familyName → bizim LastName
        public string Title { get; set; }                   // Dr., Prof. vb. (opsiyonel)
        public string Nationality { get; set; }            // opsiyonel
        public string MaritalStatus { get; set; }           // opsiyonel

        public List<ContactMediumCreateRequest> ContactMedium { get; set; } = new();
    }
}