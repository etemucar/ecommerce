using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class ProductCategoryProductSpecRelConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<ProductCategoryProductSpecRel>
    {
        public void Configure(EntityTypeBuilder<ProductCategoryProductSpecRel> builder)
        {

            builder.ToTable("product_category_product_spec_rel", Schema);
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("product_category_product_spec_rel_id").IsRequired();
            builder.Property(x => x.ProductCategoryId).HasColumnName("product_category_id").IsRequired();
            builder.Property(x => x.ProductSpecId).HasColumnName("product_spec_id").IsRequired();
            builder.Property(x => x.Priority).HasColumnName("priority").IsRequired();            
            builder.Property(x => x.IsDefault).HasColumnName("is_default").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.ProductCategory).WithMany(y => y.ProductCategoryProductSpecRels).HasForeignKey(x => x.ProductCategoryId);
            builder.HasOne(x => x.ProductSpec).WithMany(y => y.ProductCategoryProductSpecRels).HasForeignKey(x => x.ProductSpecId);
        }
    }
}


