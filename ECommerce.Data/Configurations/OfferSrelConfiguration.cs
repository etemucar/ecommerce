using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class OfferSrelConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<OfferSrel>
    {
        public void Configure(EntityTypeBuilder<OfferSrel> builder)
        {

            builder.ToTable("offer_srel", Schema); 
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("offer_srel_id").IsRequired();
            builder.Property(x => x.OfferFromId).HasColumnName("offer_from_id").IsRequired();
            builder.Property(x => x.OfferToId).HasColumnName("offer_to_id").IsRequired();
            builder.Property(x => x.OfferSrelTypeCd).HasColumnName("offer_srel_type_cd").IsRequired();
            builder.Property(x => x.ValidFrom).HasColumnName("valid_from").IsRequired();
            builder.Property(x => x.ValidThru).HasColumnName("valid_thru").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.OfferFrom).WithMany(y => y.OfferDetailsFrom).HasForeignKey(x => x.OfferFromId);
            builder.HasOne(x => x.OfferTo).WithMany(y => y.OfferDetailsTo).HasForeignKey(x => x.OfferToId);
        }
    }
}
