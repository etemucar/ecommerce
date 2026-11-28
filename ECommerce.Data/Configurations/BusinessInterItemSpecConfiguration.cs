using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class BusinessInterItemSpecConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<BusinessInterItemSpec>
    {
        public void Configure(EntityTypeBuilder<BusinessInterItemSpec> builder)
        {

            builder.ToTable("business_inter_item_spec", Schema); 
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("business_inter_item_spec_id").IsRequired();
            builder.Property(x => x.BusinessInterItemSpecCd).HasColumnName("business_inter_item_spec_cd").IsRequired();
            builder.Property(x => x.BusinessInterSpecId).HasColumnName("business_inter_spec_id").IsRequired();
            builder.Property(x => x.ParentId).HasColumnName("parent_id").IsRequired();
            builder.Property(x => x.BusinessInterItemSpecTypeCd).HasColumnName("business_inter_item_spec_type_cd").IsRequired();
            builder.Property(x => x.Name).HasColumnName("name").IsRequired();
            builder.Property(x => x.Description).HasColumnName("description").IsRequired(false);
            builder.Property(x => x.AppliedBillingRateSpecId).HasColumnName("applied_billing_rate_spec_id").IsRequired();
            builder.Property(x => x.ValidFrom).HasColumnName("valid_from").IsRequired();
            builder.Property(x => x.ValidThru).HasColumnName("valid_thru").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

        }
    }
}
