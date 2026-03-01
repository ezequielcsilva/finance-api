using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Imports.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixImportsSchemaToMatchSpec : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // import_mappings: date_column, amount_column, description_column nullable per spec
            migrationBuilder.AlterColumn<string>(
                name: "date_column",
                schema: "imports",
                table: "import_mappings",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: false);

            migrationBuilder.AlterColumn<string>(
                name: "amount_column",
                schema: "imports",
                table: "import_mappings",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: false);

            migrationBuilder.AlterColumn<string>(
                name: "description_column",
                schema: "imports",
                table: "import_mappings",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: false);

            // import_staging: description, description_normalized, dedup_hash nullable; raw_line_json -> JSONB NULL
            migrationBuilder.AlterColumn<string>(
                name: "description",
                schema: "imports",
                table: "import_staging",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: false);

            migrationBuilder.AlterColumn<string>(
                name: "description_normalized",
                schema: "imports",
                table: "import_staging",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: false);

            migrationBuilder.AlterColumn<string>(
                name: "dedup_hash",
                schema: "imports",
                table: "import_staging",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(64)",
                oldMaxLength: 64,
                oldNullable: false);

            migrationBuilder.Sql(@"
                ALTER TABLE imports.import_staging
                ALTER COLUMN raw_line_json DROP NOT NULL,
                ALTER COLUMN raw_line_json TYPE jsonb USING (
                    CASE
                        WHEN raw_line_json IS NULL OR trim(raw_line_json) = '' THEN NULL
                        ELSE raw_line_json::jsonb
                    END
                );
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER TABLE imports.import_staging
                ALTER COLUMN raw_line_json TYPE text USING raw_line_json::text,
                ALTER COLUMN raw_line_json SET NOT NULL;
            ");

            migrationBuilder.AlterColumn<string>(
                name: "dedup_hash",
                schema: "imports",
                table: "import_staging",
                type: "character varying(64)",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(64)",
                oldMaxLength: 64,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "description_normalized",
                schema: "imports",
                table: "import_staging",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "description",
                schema: "imports",
                table: "import_staging",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "description_column",
                schema: "imports",
                table: "import_mappings",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "amount_column",
                schema: "imports",
                table: "import_mappings",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "date_column",
                schema: "imports",
                table: "import_mappings",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);
        }
    }
}
