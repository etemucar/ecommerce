using Microsoft.EntityFrameworkCore.Migrations;
using System.IO;

#nullable disable

namespace ECommerce.Core.Migrations
{
    /// <inheritdoc />
    public partial class RunSqlScripts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var sqlFile = Path.Combine(@"..\ECommerce.Core\SqlScripts", "get_char_specs.sql");
            var sql = File.ReadAllText(sqlFile);
            migrationBuilder.Sql(sql);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS ecommerce.get_char_specs(text, int4);DROP TABLE IF EXISTS ecommerce.log_table;");
        }

    }
}