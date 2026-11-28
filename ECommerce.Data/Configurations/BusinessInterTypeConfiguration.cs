using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class BusinessInterTypeConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<BusinessInterType>
    {
        public void Configure(EntityTypeBuilder<BusinessInterType> builder)
        {


            builder.ToTable("business_inter_type", Schema);
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("business_inter_type_id").IsRequired();
            builder.Property(x => x.BusinessInterTypeCd).HasColumnName("business_inter_type_cd").IsRequired();
            builder.Property(x => x.Description).HasColumnName("description").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

        }
    }
}

