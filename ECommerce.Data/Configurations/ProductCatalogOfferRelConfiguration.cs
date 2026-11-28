using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class ProductCatalogOfferRelConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<ProductCatalogOfferRel>
    {
        public void Configure(EntityTypeBuilder<ProductCatalogOfferRel> builder)
        {
            builder.ToTable("product_catalog_offer_rel", Schema);
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("product_catalog_offer_rel_id").IsRequired();
            builder.Property(x => x.ProductCatalogId).HasColumnName("product_catalog_id").IsRequired();
            builder.Property(x => x.OfferId).HasColumnName("offer_id").IsRequired();
            builder.Property(x => x.Priority).HasColumnName("priority").IsRequired();
            builder.Property(x => x.ValidFrom).HasColumnName("valid_from").IsRequired();
            builder.Property(x => x.ValidThru).HasColumnName("valid_thru").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.ProductCatalog).WithMany(y => y.ProductCatalogOfferRels).HasForeignKey(x => x.ProductCatalogId);
            builder.HasOne(x => x.Offer).WithMany(y => y.ProductCatalogOfferRels).HasForeignKey(x => x.OfferId);
        }
    }
}


