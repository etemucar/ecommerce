using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class ProductSpecVolumeConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<ProductSpecVolume>
    {
        public void Configure(EntityTypeBuilder<ProductSpecVolume> builder)
        {

            builder.ToTable("product_spec_volume", Schema);
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("product_spec_volume_id").IsRequired();
            builder.Property(x => x.ProductSpecId).HasColumnName("product_spec_id").IsRequired();
            builder.Property(x => x.Value).HasColumnName("value").IsRequired();
            builder.Property(x => x.UnitTypeCd).HasColumnName("unit_type_cd").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.ProductSpec).WithMany(y => y.ProductSpecVolumes).HasForeignKey(x => x.ProductSpecId);
        }
    }
}


