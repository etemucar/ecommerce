using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ECommerce.Core.Base;
using ECommerce.Core.Model;

namespace ECommerce.Data.Configuration
{
    public class AppParamValConfiguration : EntityConfigurationBase, IEntityTypeConfiguration<AppParamVal>
    {
        public void Configure(EntityTypeBuilder<AppParamVal> builder)
        {
            builder.ToTable("app_param_val", Schema); 
            builder.HasKey(o => o.Id);
            builder.Property(x => x.Id).HasColumnName("app_param_val_id").IsRequired();
            builder.Property(x => x.ParamName).HasColumnName("param_name").IsRequired();
            builder.Property(x => x.Descr).HasColumnName("descr").IsRequired(false);
            builder.Property(x => x.ParamCode).HasColumnName("param_code").IsRequired();
            builder.Property(x => x.ParamId).HasColumnName("param_id").IsRequired();
            builder.Property(x => x.TableName).HasColumnName("table_name").IsRequired();
            builder.Property(x => x.ColumnName).HasColumnName("column_name").IsRequired();
            builder.Property(x => x.SDate).HasColumnName("sdate").IsRequired();
            builder.Property(x => x.EDate).HasColumnName("edate").IsRequired();

            builder.Property(x => x.StatusId).HasColumnName("status_id").IsRequired();
            builder.Property(x => x.IsDeleted).HasColumnName("is_deleted").IsRequired();
            builder.Property(x => x.CreatedBy).HasColumnName("created_by").IsRequired(false);
            builder.Property(x => x.CreateDate).HasColumnName("create_date").IsRequired(false);
            builder.Property(x => x.UpdatedBy).HasColumnName("updated_by").IsRequired(false);
            builder.Property(x => x.UpdateDate).HasColumnName("update_date").IsRequired(false);     

        }
    }
}
