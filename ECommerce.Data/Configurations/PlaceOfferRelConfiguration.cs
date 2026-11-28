using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class PlaceOfferRelConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<PlaceOfferRel>
    {
        public void Configure(EntityTypeBuilder<PlaceOfferRel> builder)
        {

            builder.ToTable("place_offer_rel", Schema); 
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("place_offer_rel_id").IsRequired();
            builder.Property(x => x.PlaceId).HasColumnName("place_id").IsRequired();
            builder.Property(x => x.OfferId).HasColumnName("offer_id").IsRequired();
            builder.Property(x => x.OfferStock).HasColumnName("offer_stock").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.Place).WithMany(y => y.PlaceOfferRels).HasForeignKey(f => f.PlaceId);
            builder.HasOne(x => x.Offer).WithMany(y => y.PlaceOfferRels).HasForeignKey(f => f.OfferId);

        }
    }
}
