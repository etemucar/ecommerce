using ECommerce.Service.Contracts;

namespace ECommerce.Service.Implementations
{
    public class TenantService : ITenantService
    {
        public int PartyId { get; private set; } 
        public int OrganizationId { get; private set; }

        public void SetOrganizationIds(int partyId, int organizationId)
        {
            Console.WriteLine("partyId = " + partyId);
            Console.WriteLine("organizationId = " + organizationId);
            PartyId = partyId;
            OrganizationId = organizationId;
        }
    }
}