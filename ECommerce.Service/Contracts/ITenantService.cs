namespace ECommerce.Service.Contracts
{
    public interface ITenantService
    {
        int PartyId { get; } 
        int OrganizationId { get; }
        void SetOrganizationIds(int partyId, int organizationId);

    }
}