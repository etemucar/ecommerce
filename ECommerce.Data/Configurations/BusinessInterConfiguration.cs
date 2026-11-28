using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class BusinessInterConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<BusinessInter>
    {
        public void Configure(EntityTypeBuilder<BusinessInter> builder)
        {

            builder.ToTable("business_inter", Schema); 
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("business_inter_id").IsRequired();
            builder.Property(x => x.OrganizationId).HasColumnName("organization_id").IsRequired();
            builder.Property(x => x.PartyId).HasColumnName("party_id").IsRequired();
            builder.Property(x => x.PartyRoleId).HasColumnName("party_role_id").IsRequired();
            builder.Property(x => x.ParentId).HasColumnName("paretn_idd").IsRequired();
            builder.Property(x => x.BusinessInterSpecId).HasColumnName("business_inter_spec_id").IsRequired();
            builder.Property(x => x.BusinessInterTypeCd).HasColumnName("business_inter_type_cd").IsRequired();
            builder.Property(x => x.Subject).HasColumnName("subject").IsRequired(false);
            builder.Property(x => x.Description).HasColumnName("description").IsRequired(false);
            builder.Property(x => x.Priority).HasColumnName("priority").IsRequired();
            builder.Property(x => x.StartDate).HasColumnName("start_date").IsRequired();
            builder.Property(x => x.DueDate).HasColumnName("due_date").IsRequired();
            builder.Property(x => x.CompleteDate).HasColumnName("complete_date").IsRequired();
            builder.Property(x => x.SaleChannelId).HasColumnName("sale_channel_id").IsRequired();
            builder.Property(x => x.AssignedToPartyId).HasColumnName("assigned_to_party_id").IsRequired();
            builder.Property(x => x.AssignedToTeamId).HasColumnName("assigned_to_team_id").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.Organization).WithMany(y => y.BusinessInters).HasForeignKey(x => x.OrganizationId);
            builder.HasOne(x => x.Party).WithMany(y => y.BusinessInters).HasForeignKey(x => x.PartyId);
            builder.HasOne(x => x.PartyRole).WithMany(y => y.BusinessInters).HasForeignKey(x => x.PartyRoleId);
            //builder.HasOne(x => x.BusinessInterSpec).WithMany(y => y.BusinessInters).HasForeignKey(x => x.BusinessInterSpecId).IsRequired(false);
        }
    }
}
