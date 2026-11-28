using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class ItemPriceConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<ItemPrice>
    {
        public void Configure(EntityTypeBuilder<ItemPrice> builder)
        {
     
            builder.ToTable("item_price", Schema); 
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("item_price_id").IsRequired();
            builder.Property(x => x.EntityType).HasColumnName("entity_type").IsRequired();
            builder.Property(x => x.EntityId).HasColumnName("entity_id").IsRequired();
            builder.Property(x => x.OfferPriceId).HasColumnName("offer_price_id").IsRequired();
            builder.Property(x => x.OfferPriceTypeCd).HasColumnName("offer_price_type_cd").IsRequired();
            builder.Property(x => x.Price).HasColumnName("price").IsRequired();
            builder.Property(x => x.CurrencyCode).HasColumnName("currency_code").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

        }
    }
}
