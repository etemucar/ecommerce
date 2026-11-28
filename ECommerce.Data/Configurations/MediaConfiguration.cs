using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class MediaConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<Media>
    {
        public void Configure(EntityTypeBuilder<Media> builder)
        {

            builder.ToTable("media", Schema);
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("media_id").IsRequired();
            builder.Property(x => x.MediaTypeCd).HasColumnName("media_type_cd").IsRequired();
            builder.Property(x => x.Url).HasColumnName("url").IsRequired();
            builder.Property(x => x.Title).HasColumnName("title").IsRequired();
            builder.Property(x => x.Description).HasColumnName("description").IsRequired(false);
            builder.Property(x => x.OriginalFileName).HasColumnName("original_file_name").IsRequired(false);
            builder.Property(x => x.FileExtention).HasColumnName("file_extention").IsRequired(false);
            builder.Property(x => x.Hash).HasColumnName("hash").IsRequired(false);
            builder.Property(x => x.PHash).HasColumnName("phash").IsRequired();
            builder.Property(x => x.Size).HasColumnName("size").IsRequired(false);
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

