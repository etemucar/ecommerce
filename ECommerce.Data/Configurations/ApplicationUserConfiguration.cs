using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class ApplicationUserConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.ToTable("application_user", Schema); 
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("application_user_id").IsRequired();
            builder.Property(x => x.OrganizationId).HasColumnName("organization_id").IsRequired();
            builder.Property(x => x.PartyRoleId).HasColumnName("party_role_id").IsRequired();
            builder.Property(x => x.EMail).HasColumnName("email").IsRequired();
            builder.Property(x => x.Password).HasColumnName("password").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.PartyRole).WithOne(y => y.ApplicationUser);
            builder.HasOne(x => x.Organization).WithMany(y => y.ApplicationUsers).HasForeignKey(x => x.OrganizationId);
        }
    }
}
