using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class PartyRoleTypePermissionRelConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<PartyRoleTypePermissionRel>
    {
        public void Configure(EntityTypeBuilder<PartyRoleTypePermissionRel> builder)
        {

            builder.ToTable("party_role_type_permission_rel", Schema); 
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("party_role_type_permission_rel_id").IsRequired();
            builder.Property(x => x.PartyRoleTypeId).HasColumnName("party_role_type_id").IsRequired();
            builder.Property(x => x.PermissionId).HasColumnName("permission_id").IsRequired();
            builder.Property(x => x.SDate).HasColumnName("sdate").IsRequired();
            builder.Property(x => x.EDate).HasColumnName("edate").IsRequired(false);

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.Permission).WithMany(y => y.PartyRoleTypePermissionRels).HasForeignKey(f => f.PermissionId);
        }
    }
}
