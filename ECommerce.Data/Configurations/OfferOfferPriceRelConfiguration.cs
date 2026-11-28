using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class OfferOfferPriceRelConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<OfferOfferPriceRel>
    {
        public void Configure(EntityTypeBuilder<OfferOfferPriceRel> builder)
        {

            builder.ToTable("offer_offer_price_rel", Schema); 
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("offer_offer_price_rel_id").IsRequired();
            builder.Property(x => x.OfferFromId).HasColumnName("offer_from_id").IsRequired();
            builder.Property(x => x.OfferToId).HasColumnName("offer_to_id").IsRequired();
            builder.Property(x => x.OfferPriceId).HasColumnName("offer_price_id").IsRequired();
            builder.Property(x => x.OfferPriceCategoryCd).HasColumnName("offer_price_category_cd").IsRequired(false);
            builder.Property(x => x.Priority).HasColumnName("priority").IsRequired();
            builder.Property(x => x.ValidFrom).HasColumnName("valid_from").IsRequired();
            builder.Property(x => x.ValidThru).HasColumnName("valid_thru").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.OfferFrom).WithMany(y => y.OfferOfferPriceRelFroms).HasForeignKey(x => x.OfferFromId);
            builder.HasOne(x => x.OfferTo).WithMany(y => y.OfferOfferPriceRelToes).HasForeignKey(x => x.OfferToId);
            builder.HasOne(x => x.OfferPrice).WithMany(y => y.OfferOfferPriceRels).HasForeignKey(x => x.OfferPriceId);

        }
    }
}
