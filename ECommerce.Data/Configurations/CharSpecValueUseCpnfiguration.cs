using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class CharSpecValueUseConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<CharSpecValueUse>
    {
        public void Configure(EntityTypeBuilder<CharSpecValueUse> builder)
        {

            builder.ToTable("char_spec_value_use", Schema);
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("char_spec_value_use_id").IsRequired();
            builder.Property(x => x.CharSpecUseId).HasColumnName("char_spec_use_id").IsRequired();
            builder.Property(x => x.CharSpecValueId).HasColumnName("char_spec_value_id").IsRequired();
            builder.Property(x => x.UseValue).HasColumnName("use_value").IsRequired();
            builder.Property(x => x.IsDefault).HasColumnName("is_default").IsRequired();
            builder.Property(x => x.ValidFrom).HasColumnName("valid_from").IsRequired();
            builder.Property(x => x.ValidThru).HasColumnName("valid_thru").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.CharSpecUse).WithMany(y => y.CharSpecValueUses).HasForeignKey(x => x.CharSpecUseId);
            builder.HasOne(x => x.CharSpecValue).WithMany(y => y.CharSpecValueUses).HasForeignKey(x => x.CharSpecValueId);
        }
    }
}

