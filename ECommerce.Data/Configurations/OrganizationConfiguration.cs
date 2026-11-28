using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class OrganizationConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<Organization>
    {
        public void Configure(EntityTypeBuilder<Organization> builder)
        {
            builder.ToTable("organization", Schema); 
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("organization_id").IsRequired();
            builder.Property(x => x.PartyId).HasColumnName("party_id").IsRequired();
            builder.Property(x => x.Name).HasColumnName("name").IsRequired();
            builder.Property(x => x.TaxOffice).HasColumnName("tax_office").IsRequired(false);
            builder.Property(x => x.TaxNumber).HasColumnName("tax_number").IsRequired();
            builder.Property(x => x.IdentityNumber).HasColumnName("identity_number").IsRequired();
            builder.Property(x => x.TradeName).HasColumnName("trade_name").IsRequired(false);
            builder.Property(x => x.TradeRegisterNumber).HasColumnName("trade_register_number").IsRequired();
            builder.Property(x => x.MersisNo).HasColumnName("mersis_no").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.Party).WithOne(y => y.Organization).HasForeignKey<Organization>(f => f.PartyId);
        }
    }
}
