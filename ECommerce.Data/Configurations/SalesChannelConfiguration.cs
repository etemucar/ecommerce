using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class SalesChannelConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<SalesChannel>
    {
        public void Configure(EntityTypeBuilder<SalesChannel> builder)
        {

            builder.ToTable("sales_channel", Schema); 
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("sales_channel_id").IsRequired();
            builder.Property(x => x.OrganizationId).HasColumnName("organization_id").IsRequired();
            builder.Property(x => x.ParentId).HasColumnName("parent_id").IsRequired();
            builder.Property(x => x.SalesChannelCd).HasColumnName("sales_channel_cd").IsRequired();
            builder.Property(x => x.SalesChannelTypeCd).HasColumnName("sales_channel_type_cd").IsRequired();
            builder.Property(x => x.Name).HasColumnName("name").IsRequired();
            builder.Property(x => x.Description).HasColumnName("description").IsRequired(false);

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.Organization).WithMany(y => y.SalesChannels).HasForeignKey(f => f.OrganizationId);
        }
    }
}
