using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class ContactMediumConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<ContactMedium>
    {
        public void Configure(EntityTypeBuilder<ContactMedium> builder)
        {

            builder.ToTable("contact_medium", Schema); 
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("contact_medium_id").IsRequired();
            builder.Property(x => x.PartyId).HasColumnName("party_id").IsRequired();
            builder.Property(x => x.MediumType).HasColumnName("medium_type").IsRequired();
            builder.Property(x => x.IsPreferred).HasColumnName("is_preferred").IsRequired();
            builder.Property(x => x.PhoneNumber).HasColumnName("phone_number").IsRequired(false);
            builder.Property(x => x.Email).HasColumnName("email").IsRequired(false);
            builder.Property(x => x.AddressId).HasColumnName("address_id").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.Party).WithMany(y => y.ContactMedium).HasForeignKey(f => f.PartyId);
        }
    }
}
