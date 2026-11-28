using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class OfferOfferCategoryRelConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<OfferOfferCategoryRel>
    {
        public void Configure(EntityTypeBuilder<OfferOfferCategoryRel> builder)
        {

            builder.ToTable("offer_offer_category_rel", Schema); 
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("offer_offer_category_rel_id").IsRequired();
            builder.Property(x => x.OfferId).HasColumnName("offer_id").IsRequired();
            builder.Property(x => x.OfferCategoryId).HasColumnName("offer_category_id").IsRequired();
            builder.Property(x => x.PrimaryFlag).HasColumnName("primary_flag").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.Offer).WithMany(y => y.OfferOfferCategoryRels).HasForeignKey(f => f.OfferId);
            builder.HasOne(x => x.OfferCategory).WithMany(y => y.OfferOfferCategoryRels).HasForeignKey(f => f.OfferCategoryId);

        }
    }
}
