namespace ECommerce.Service.Features.Shared
{
    public class PartyOrPartyRoleModel
    {
        public string Id { get; set; }
        public string Type { get; set; }
    }

    public class RelatedPartyModel
    {
        public string Role { get; set; } // "Owner", "Creator" vs.
        public PartyOrPartyRoleModel PartyOrPartyRole { get; set; } = new();
    }    
}