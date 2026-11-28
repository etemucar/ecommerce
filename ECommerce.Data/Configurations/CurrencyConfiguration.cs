using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class CurrencyConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<Currency>
    {
        public void Configure(EntityTypeBuilder<Currency> builder)
        {

            builder.ToTable("currency", Schema); 
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("currency_id").IsRequired();
            builder.Property(x => x.Code).HasColumnName("code").IsRequired();
            builder.Property(x => x.Name).HasColumnName("name").IsRequired();
            builder.Property(x => x.HtmlEntity).HasColumnName("html_entity").IsRequired(false);
            builder.Property(x => x.FontArial).HasColumnName("font_arial").IsRequired(false);
            builder.Property(x => x.FontCode2000).HasColumnName("font_code2000").IsRequired(false);
            builder.Property(x => x.UnicodeDecimal).HasColumnName("unicode_decimal").IsRequired(false);
            builder.Property(x => x.UnicodeHex).HasColumnName("unicode_hex").IsRequired(false);
            builder.Property(x => x.InLeft).HasColumnName("in_left").IsRequired(false);
            builder.Property(x => x.DecimalPlaces).HasColumnName("decimal_places").IsRequired(false);
            builder.Property(x => x.DecimalSeparator).HasColumnName("decimal_separator").IsRequired(false);
            builder.Property(x => x.ThousandSeparator).HasColumnName("thousand_separator").IsRequired(false);

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

        }
    }
}
