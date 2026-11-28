using ECommerce.Core.Base;
using ECommerce.Core.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class AllSpecsConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<AllSpecs>
{
    public void Configure(EntityTypeBuilder<AllSpecs> builder)
    {
        builder.HasNoKey();
        builder.ToView("get_char_specs"); // veya ToFunction
    }
}