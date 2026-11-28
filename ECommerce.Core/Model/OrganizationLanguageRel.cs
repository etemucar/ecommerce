using ECommerce.Core.Base;

namespace ECommerce.Core.Model
{
    public class OrganizationLanguageRel : ModelBase 
    {
        public int OrganizationId { get; set; }
        public string LanguageCd { get; set; }

        public virtual Organization Organization { get; set; }
   }
}