using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class AddressConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<Address>
    {
        public void Configure(EntityTypeBuilder<Address> builder)
        {

            builder.ToTable("address", Schema); 
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("address_id").IsRequired();
            builder.Property(x => x.CountryId).HasColumnName("country_id").IsRequired();
            builder.Property(x => x.CityId).HasColumnName("city_id").IsRequired();
            builder.Property(x => x.DistrictId).HasColumnName("district_id").IsRequired();
            builder.Property(x => x.NeighborhoodId).HasColumnName("neighborhood_id").IsRequired(false);
            builder.Property(x => x.Street).HasColumnName("street").IsRequired(false);
            builder.Property(x => x.PostalCode).HasColumnName("postal_code").IsRequired(false);
            builder.Property(x => x.StreetLine1).HasColumnName("street_line1").IsRequired(false);
            builder.Property(x => x.StreetLine2).HasColumnName("street_line2").IsRequired(false);

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

        }
    }
}
