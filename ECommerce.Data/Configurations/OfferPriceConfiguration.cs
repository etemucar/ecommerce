using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class OfferPriceConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<OfferPrice>
    {
        public void Configure(EntityTypeBuilder<OfferPrice> builder)
        {

            builder.ToTable("offer_price", Schema); 
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("offer_price_id").IsRequired();
            builder.Property(x => x.OrganizationId).HasColumnName("organization_id").IsRequired();
            builder.Property(x => x.OfferPriceTypeCd).HasColumnName("offer_price_type_cd").IsRequired();
            builder.Property(x => x.Name).HasColumnName("name").IsRequired();
            builder.Property(x => x.Description).HasColumnName("description").IsRequired(false);
            builder.Property(x => x.RunFrequency).HasColumnName("run_frequency").IsRequired(false);
            builder.Property(x => x.RunFrequencyTypeCd).HasColumnName("run_frequency_type_cd").IsRequired(false);
            builder.Property(x => x.CurrencyCode).HasColumnName("currency_code").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.Organization).WithMany(y => y.OfferPrices).HasForeignKey(x => x.OrganizationId);

        }
    }
}
