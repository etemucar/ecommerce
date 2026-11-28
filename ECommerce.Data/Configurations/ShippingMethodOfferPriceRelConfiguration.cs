using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class ShippingMethodOfferPriceRelConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<ShippingMethodOfferPriceRel>
    {
        public void Configure(EntityTypeBuilder<ShippingMethodOfferPriceRel> builder)
        {
            builder.ToTable("shipping_method_offer_price_rel", Schema);
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("shipping_method_offer_price_rel_id").IsRequired();
            builder.Property(x => x.ShippingMethodId).HasColumnName("shipping_method_id").IsRequired();
            builder.Property(x => x.OfferPriceId).HasColumnName("offer_price_id").IsRequired();
            builder.Property(x => x.ValidFrom).HasColumnName("valid_from").IsRequired();
            builder.Property(x => x.ValidThru).HasColumnName("valid_thru").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.ShippingMethod).WithMany(y => y.ShippingMethodOfferPriceRels).HasForeignKey(f => f.ShippingMethodId);
            builder.HasOne(x => x.OfferPrice).WithMany(y => y.ShippingMethodOfferPriceRels).HasForeignKey(f => f.OfferPriceId);

        }
    }
}

