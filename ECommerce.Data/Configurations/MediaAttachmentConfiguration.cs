using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class MediaAttachmentConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<MediaAttachment>
    {
        public void Configure(EntityTypeBuilder<MediaAttachment> builder)
        {

            builder.ToTable("media_attachment", Schema);
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("media_attachment_id").IsRequired();
            builder.Property(x => x.MediaId).HasColumnName("media_id").IsRequired();
            builder.Property(x => x.EntityType).HasColumnName("entity_type").IsRequired();
            builder.Property(x => x.EntityId).HasColumnName("entity_id").IsRequired();
            builder.Property(x => x.MetaData).HasColumnName("meta_data").IsRequired();            
            builder.Property(x => x.Priority).HasColumnName("priority").IsRequired();            
            builder.Property(x => x.IsDefault).HasColumnName("is_default").IsRequired();
            builder.Property(x => x.ValidFrom).HasColumnName("valid_from").IsRequired();
            builder.Property(x => x.ValidThru).HasColumnName("valid_thru").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.Media).WithMany(y => y.MediaAttachments).HasForeignKey(x => x.MediaId);
        }
    }
}

