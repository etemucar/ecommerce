using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class ContentConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<Content>
    {
        public void Configure(EntityTypeBuilder<Content> builder)
        {
            builder.ToTable("content", Schema);
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("content_id").IsRequired();
            builder.Property(x => x.EntityType).HasColumnName("entity_type").IsRequired();
            builder.Property(x => x.EntityId).HasColumnName("entity_id").IsRequired();
            builder.Property(x => x.ContentType).HasColumnName("content_type").IsRequired();            
            builder.Property(x => x.Text).HasColumnName("text").IsRequired();            
            builder.Property(x => x.ValidFrom).HasColumnName("valid_from").IsRequired();
            builder.Property(x => x.ValidThru).HasColumnName("valid_thru").IsRequired();
            builder.Property(x => x.LanguageCd).HasColumnName("language_cd").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

        }
    }
}

