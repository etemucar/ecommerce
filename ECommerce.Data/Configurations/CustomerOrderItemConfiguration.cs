using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class CustomerOrderItemConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<CustomerOrderItem>
    {
        public void Configure(EntityTypeBuilder<CustomerOrderItem> builder)
        {
            builder.ToTable("customer_order_item", Schema);
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("customer_order_item_id").IsRequired();
            builder.Property(x => x.CustomerOrderId).HasColumnName("customer_order_id").IsRequired();
            builder.Property(x => x.OfferFromId).HasColumnName("offer_from_id").IsRequired();
            builder.Property(x => x.OfferToId).HasColumnName("offer_to_id").IsRequired();
            builder.Property(x => x.Quantity).HasColumnName("quantity").IsRequired();
            builder.Property(x => x.UnitPrice).HasColumnName("unit_price").IsRequired();
            builder.Property(x => x.DiscountAmount).HasColumnName("discount_amount").IsRequired();
            builder.Property(x => x.ItemPrice).HasColumnName("item_price").IsRequired();
            builder.Property(x => x.TaxAmount).HasColumnName("tax_amount").IsRequired();
            builder.Property(x => x.TotalAmount).HasColumnName("total_amount").IsRequired();
            builder.Property(x => x.CurrencyCode).HasColumnName("currency_code").IsRequired();
            builder.Property(x => x.Weight).HasColumnName("weight").IsRequired();
            builder.Property(x => x.Dimensions).HasColumnName("dimensions").IsRequired();
            builder.Property(x => x.ReturnedQuantity).HasColumnName("returned_quantity").IsRequired(false);
            builder.Property(x => x.ReturnReason).HasColumnName("return_reason").IsRequired(false);
            builder.Property(x => x.ReturnStatusId).HasColumnName("return_status_id").IsRequired(false);

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.CustomerOrder).WithMany(y => y.CustomerOrderItems).HasForeignKey(f => f.CustomerOrderId);


        }
    }
}

