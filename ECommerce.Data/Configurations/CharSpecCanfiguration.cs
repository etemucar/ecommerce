using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class CharSpecConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<CharSpec>
    {
        public void Configure(EntityTypeBuilder<CharSpec> builder)
        {

            builder.ToTable("char_spec", Schema);
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("char_spec_id").IsRequired();
            builder.Property(x => x.OrganizationId).HasColumnName("organization_id").IsRequired();
            builder.Property(x => x.CharSpecCd).HasColumnName("char_spec_cd").IsRequired();
            builder.Property(x => x.CharSpecCategoryCd).HasColumnName("char_spec_category_cd").IsRequired();
            builder.Property(x => x.CharSpecDataTypeCd).HasColumnName("char_spec_data_type_cd").IsRequired();
            builder.Property(x => x.CharSpecTypeCd).HasColumnName("char_spec_type_cd").IsRequired();
            builder.Property(x => x.Name).HasColumnName("name").IsRequired();
            builder.Property(x => x.Description).HasColumnName("description").IsRequired(false);
            builder.Property(x => x.MinCardinality).HasColumnName("min_cardinality").IsRequired();
            builder.Property(x => x.MaxCardinality).HasColumnName("max_cardinality").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.Organization).WithMany(y => y.CharSpecs).HasForeignKey(x => x.OrganizationId);
        }
    }
}

