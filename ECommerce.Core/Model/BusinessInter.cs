using ECommerce.Core.Base;

namespace ECommerce.Core.Model
{
    public class BusinessInter : ModelBase
    {

        public int OrganizationId { get; set; }
        public int PartyId { get; set; }
        public int PartyRoleId { get; set; }
        public int ParentId { get; set; }
        public int BusinessInterSpecId { get; set; } //Sale
        public int BusinessInterTypeCd { get; set; } //Sale
        public string? Subject { get; set; }
        public string? Description { get; set; }
        public string Priority { get; set; } //LOW / MEDIUM / HIGH / CRITICAL
        public DateOnly StartDate { get; set; }
        public DateOnly DueDate { get; set; }
        public DateOnly CompleteDate { get; set; }
        public int SaleChannelId { get; set; }
        public int AssignedToPartyId { get; set; }
        public int AssignedToTeamId { get; set; }

        public virtual Organization Organization { get; set; }
        public virtual Party Party { get; set; }
        public virtual PartyRole PartyRole { get; set; }
        //public virtual BusinessInterSpec? BusinessInterSpec { get; set; }        
        public virtual CustomerOrder? CustomerOrder { get; set; }

        public virtual ICollection<BusinessInterItem> BusinessInterItems { get; set; }
    }

}

               
