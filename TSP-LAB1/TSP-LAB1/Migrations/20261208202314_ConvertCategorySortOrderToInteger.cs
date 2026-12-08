using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TSP_LAB1.Migrations
{
    /// <inheritdoc />
    public partial class ConvertCategorySortOrderToInteger : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Provjera: svaki SortOrder mora imati 1 do 4 znamenke, inače migracija baca grešku
            migrationBuilder.Sql("""
        DO $$
        BEGIN
            IF EXISTS (
                SELECT 1 FROM "Categories"
                WHERE "SortOrder" !~ '^[0-9]{1,4}$'
            ) THEN
                RAISE EXCEPTION 'Migracija prekinuta: SortOrder mora sadržavati od 1 do 4 znamenke.';
            END IF;
        END $$;
        """);

            // 2. Konverzija text -> integer
            migrationBuilder.Sql("""
        ALTER TABLE "Categories"
        ALTER COLUMN "SortOrder" TYPE integer
        USING "SortOrder"::integer;
        """);

            // 3. Ograničenje 0..9999 tek nakon konverzije
            migrationBuilder.AddCheckConstraint(
                name: "CK_Category_SortOrder",
                table: "Categories",
                sql: "\"SortOrder\" BETWEEN 0 AND 9999");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Category_SortOrder",
                table: "Categories");

            migrationBuilder.Sql("""
        ALTER TABLE "Categories"
        ALTER COLUMN "SortOrder" TYPE text
        USING "SortOrder"::text;
        """);
        }
    }
}
