using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class ProductCatalogConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<ProductCatalog>
    {
        public void Configure(EntityTypeBuilder<ProductCatalog> builder)
        {

            builder.ToTable("product_catalog", Schema); 
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("product_catalog_id").IsRequired();
            builder.Property(x => x.OrganizationId).HasColumnName("organization_id").IsRequired();
            builder.Property(x => x.ProductCatalogCd).HasColumnName("product_catalog_cd").IsRequired();
            builder.Property(x => x.Name).HasColumnName("name").IsRequired();
            builder.Property(x => x.Description).HasColumnName("description").IsRequired(false);
            builder.Property(x => x.ValidFrom).HasColumnName("valid_from").IsRequired();
            builder.Property(x => x.ValidThru).HasColumnName("valid_thru").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.Organization).WithMany(y => y.ProductCatalogs).HasForeignKey(f => f.OrganizationId);

        }
    }
}
