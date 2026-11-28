using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class OrganizationLanguageRelConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<OrganizationLanguageRel>
    {
        public void Configure(EntityTypeBuilder<OrganizationLanguageRel> builder)
        {

            builder.ToTable("organization_language_rel", Schema);
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("organization_language_rel_id").IsRequired();
            builder.Property(x => x.OrganizationId).HasColumnName("organization_id").IsRequired();
            builder.Property(x => x.LanguageCd).HasColumnName("language_cd").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);
            
            builder.HasOne(x => x.Organization).WithMany(y => y.OrganizationLanguageRels).HasForeignKey(f => f.OrganizationId);

        }
    }
}
