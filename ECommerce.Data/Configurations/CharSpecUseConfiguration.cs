using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class CharSpecUseConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<CharSpecUse>
    {
        public void Configure(EntityTypeBuilder<CharSpecUse> builder)
        {
            builder.ToTable("char_spec_use", Schema);
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("char_spec_use_id").IsRequired();
            builder.Property(x => x.CharSpecId).HasColumnName("char_spec_id").IsRequired();
            builder.Property(x => x.CharSpecUseCd).HasColumnName("char_spec__use_cd").IsRequired();
            builder.Property(x => x.EntityType).HasColumnName("entity_type").IsRequired();
            builder.Property(x => x.EntityId).HasColumnName("entity_id").IsRequired();
            builder.Property(x => x.ValidFrom).HasColumnName("valid_from").IsRequired();
            builder.Property(x => x.ValidThru).HasColumnName("valid_thru").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.CharSpec).WithMany(y => y.CharSpecUses).HasForeignKey(x => x.CharSpecId);
        }
    }
}

