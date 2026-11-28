using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class CharSpecValueConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<CharSpecValue>
    {
        public void Configure(EntityTypeBuilder<CharSpecValue> builder)
        {
            builder.ToTable("char_spec_value", Schema);
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("char_spec_value_id").IsRequired();
            builder.Property(x => x.CharSpecId).HasColumnName("char_spec_id").IsRequired();
            builder.Property(x => x.CharSpecValueCd).HasColumnName("char_spec_value_cd").IsRequired();
            builder.Property(x => x.Description).HasColumnName("description").IsRequired(false);
            builder.Property(x => x.UnitTypeCd).HasColumnName("unit_type_cd").IsRequired();
            builder.Property(x => x.IsDefault).HasColumnName("is_default").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();           
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.CharSpec).WithMany(y => y.CharSpecValues).HasForeignKey(x => x.CharSpecId);
        }
    }
}

