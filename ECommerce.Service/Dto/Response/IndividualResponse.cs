using System.Collections.Generic;

namespace ECommerce.Service.Dto.Response
{
    public class IndividualResponse
    {
        public int PartyId { get; set; }
        public string Name { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string Status { get; set; } = "validated";

        public List<ContactMediumResponse> ContactMedium { get; set; } = new();
    }

    public class ContactMediumResponse
    {
        public bool Preferred { get; set; }
        public string MediumType { get; set; } = null!;
        public Dictionary<string, object> Characteristic { get; set; } = new();
    }
}