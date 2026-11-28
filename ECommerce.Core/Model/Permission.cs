using ECommerce.Core.Base;

namespace ECommerce.Core.Model {
    public class Permission : ModelBase
    {
        public string PermissionName { get; set; }
        public string Function { get; set; }
        public string Route { get; set; }

        public virtual ICollection<PartyRoleTypePermissionRel> PartyRoleTypePermissionRels { get; set; }
   }
}
