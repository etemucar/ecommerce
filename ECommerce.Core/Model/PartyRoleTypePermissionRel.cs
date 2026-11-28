using ECommerce.Core.Base;

namespace ECommerce.Core.Model
{
    public class PartyRoleTypePermissionRel : ModelBase 
    {
        public int PartyRoleTypeId { get; set; }
        public int PermissionId { get; set; }
        public DateTime SDate { get; set; }
        public DateTime? EDate { get; set; }

        public virtual Permission Permission { get; set; }

    }
}