using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class RelatedPartyConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<RelatedParty>
    {
        public void Configure(EntityTypeBuilder<RelatedParty> builder)
        {

            builder.ToTable("related_party", Schema);
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("related_party_id").IsRequired();
            builder.Property(x => x.PartyId).HasColumnName("party_id").IsRequired();
            builder.Property(x => x.Name).HasColumnName("name").IsRequired();
            builder.Property(x => x.EntityType).HasColumnName("entity_type").IsRequired();
            builder.Property(x => x.EntityId).HasColumnName("entity_id").IsRequired();
            builder.Property(x => x.Role).HasColumnName("role").IsRequired();
            builder.Property(x => x.Type).HasColumnName("type").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.Party).WithMany(y => y.RelatedParties).HasForeignKey(x => x.PartyId);
        }
    }
}


