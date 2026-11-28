using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class PartyRoleConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<PartyRole>
    {
        public void Configure(EntityTypeBuilder<PartyRole> builder)
        {
            builder.ToTable("party_role", Schema); 
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("party_role_id").IsRequired();
            builder.Property(x => x.PartyId).HasColumnName("party_id").IsRequired();;
            builder.Property(x => x.IndividualId).HasColumnName("individual_id").IsRequired(false);;
            builder.Property(x => x.OrganizationId).HasColumnName("organization_id").IsRequired(false);;
            builder.Property(x => x.PartyRoleTypeId).HasColumnName("party_role_type_id").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.Party).WithMany(y => y.PartyRoles).HasForeignKey(f => f.PartyId);
            builder.HasOne(x => x.PartyRoleType).WithMany(y => y.PartyRoles).HasForeignKey(f => f.PartyRoleTypeId);
        }
    }
}
