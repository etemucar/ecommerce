using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class BusinessInterItemConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<BusinessInterItem>
    {
        public void Configure(EntityTypeBuilder<BusinessInterItem> builder)
        {


            builder.ToTable("business_inter_item", Schema);
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("business_inter_item_id").IsRequired();
            builder.Property(x => x.BusinessInterId).HasColumnName("business_inter_id").IsRequired();
            builder.Property(x => x.EntityType).HasColumnName("entity_type").IsRequired();
            builder.Property(x => x.EntityId).HasColumnName("entity_id").IsRequired();
            builder.Property(x => x.Role).HasColumnName("role").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.BusinessInter).WithMany(y => y.BusinessInterItems).HasForeignKey(x => x.BusinessInterId);
        }
    }
}

