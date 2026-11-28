using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class CustomerOrderConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<CustomerOrder>
    {
        public void Configure(EntityTypeBuilder<CustomerOrder> builder)
        {

            builder.ToTable("customer_order", Schema);
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("customer_order_id").IsRequired();
            builder.Property(x => x.PartyId).HasColumnName("party_id").IsRequired();
            builder.Property(x => x.PartyRoleId).HasColumnName("party_role_id").IsRequired();
            builder.Property(x => x.BusinessInterId).HasColumnName("business_inter_id").IsRequired();
            builder.Property(x => x.QuoteId).HasColumnName("quote_id").IsRequired();
            builder.Property(x => x.OrderNumber).HasColumnName("order_number").IsRequired();
            builder.Property(x => x.OrderDate).HasColumnName("order_date").IsRequired();
            builder.Property(x => x.TotalAmount).HasColumnName("total_amount").IsRequired();
            builder.Property(x => x.TaxAmount).HasColumnName("tax_amount").IsRequired();
            builder.Property(x => x.DiscountAmount).HasColumnName("discount_amount").IsRequired();
            builder.Property(x => x.ShippingCost).HasColumnName("shipping_cost").IsRequired();
            builder.Property(x => x.CurrencyCode).HasColumnName("currency_code").IsRequired();
            builder.Property(x => x.PaymentMethodId).HasColumnName("payment_method_id").IsRequired();
            builder.Property(x => x.PaymentStatusId).HasColumnName("payment_status_id").IsRequired();
            builder.Property(x => x.ShippingMethodId).HasColumnName("shipping_method_id").IsRequired();
            builder.Property(x => x.ShippingAddressId).HasColumnName("shipping_address_id").IsRequired();
            builder.Property(x => x.BillingAddressId).HasColumnName("billing_address_id").IsRequired();
            builder.Property(x => x.ExpectedDeliveryDate).HasColumnName("expected_delivery_date").IsRequired(false);
            builder.Property(x => x.ActualDeliveryDate).HasColumnName("actual_delivery_date").IsRequired(false);
            builder.Property(x => x.SaleChannelId).HasColumnName("sale_channel_id").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.BusinessInter).WithOne(y => y.CustomerOrder);
            builder.HasOne(x => x.PartyRole).WithMany(y => y.CustomerOrders).HasForeignKey(f => f.PartyId);
            builder.HasOne(x => x.PartyRole).WithMany(y => y.CustomerOrders).HasForeignKey(f => f.PartyRoleId);


        }
    }
}
