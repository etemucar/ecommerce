using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class CustomerOrderShipppingMethodRelConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<CustomerOrderShipppingMethodRel>
    {
        public void Configure(EntityTypeBuilder<CustomerOrderShipppingMethodRel> builder)
        {
            builder.ToTable("customer_ order_shippping_method_rel", Schema);
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("customer_ order_shippping_method_rel").IsRequired();
            builder.Property(x => x.CustomerOrderId).HasColumnName("customer_rder_id").IsRequired();
            builder.Property(x => x.ShippingMethodId).HasColumnName("shipping_method_id").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.CustomerOrder).WithMany(y => y.CustomerOrderShipppingMethodRels).HasForeignKey(f => f.CustomerOrderId);
            builder.HasOne(x => x.ShippingMethod).WithMany(y => y.CustomerOrderShipppingMethodRels).HasForeignKey(f => f.ShippingMethodId);

        }
    }
}

