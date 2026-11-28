using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class PartyRoleAccountConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<PartyRoleAccount>
    {
        public void Configure(EntityTypeBuilder<PartyRoleAccount> builder)
        {
            
            builder.ToTable("party_role_account", Schema); 
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("party_role_account_id").IsRequired();
            builder.Property(x => x.PartyRoleId).HasColumnName("party_role_id").IsRequired();
            builder.Property(x => x.CurrencyCode).HasColumnName("currency_code").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);

            builder.HasOne(x => x.PartyRole).WithOne(y => y.PartyRoleAccount).HasForeignKey<PartyRoleAccount>(f => f.PartyRoleId);
        }
    }
}
