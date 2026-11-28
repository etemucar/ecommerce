using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddGeoDataFromJSON : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger("Migration");
            logger.LogInformation("Geo Data migration started");

            var sqlScriptPath = Path.Combine(Directory.GetCurrentDirectory(), @"..\ECommerce.Core\SqlScripts", "geo_data_seed.sql");
            if (!File.Exists(sqlScriptPath))
            {
                logger.LogError($"SQL Script dosyası bulunamadı: {sqlScriptPath}");
                throw new FileNotFoundException($"SQL Script dosyası bulunamadı: {sqlScriptPath}");
            }

            var sqlScript = File.ReadAllText(sqlScriptPath);
            migrationBuilder.Sql(sqlScript);
            logger.LogInformation("Geo Data migration completed successfully");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("TRUNCATE TABLE neighborhood, town, district, city RESTART IDENTITY CASCADE;");
        }    
    
    }
}
