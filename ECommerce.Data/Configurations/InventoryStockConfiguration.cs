using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class InventoryStockConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<InventoryStock>
    {
        public void Configure(EntityTypeBuilder<InventoryStock> builder)
        {
            builder.ToTable("inventory_stock", Schema);
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("inventory_stock_id").IsRequired();
            builder.Property(x => x.ProductSpecId).HasColumnName("product_spec_id").IsRequired();
            builder.Property(x => x.Quantity).HasColumnName("quantity").IsRequired();
            builder.Property(x => x.QuantityLowLevel).HasColumnName("quantity_low_level").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.ProductSpec).WithMany(y => y.InventoryStocks).HasForeignKey(x => x.ProductSpecId);

        }
    }
}

