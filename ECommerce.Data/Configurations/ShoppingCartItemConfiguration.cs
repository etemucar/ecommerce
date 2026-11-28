using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class ShoppingCartItemConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<ShoppingCartItem>
    {
        public void Configure(EntityTypeBuilder<ShoppingCartItem> builder)
        {

            builder.ToTable("shopping_cart_item", Schema); 
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("shopping_cart_item_id").IsRequired();
            builder.Property(x => x.ShoppingCartId).HasColumnName("shopping_cart_id").IsRequired();
            builder.Property(x => x.OfferSrelId).HasColumnName("offer_srel_id").IsRequired();
            builder.Property(x => x.Quantity).HasColumnName("quantity").IsRequired();
            builder.Property(x => x.Action).HasColumnName("action").IsRequired(false);

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.ShoppingCart).WithMany(y => y.ShoppingCartItems).HasForeignKey(f => f.ShoppingCartId);
            builder.HasOne(x => x.OfferSrel).WithMany(y => y.ShoppingCartItems).HasForeignKey(f => f.OfferSrelId);
        }
    }
}
