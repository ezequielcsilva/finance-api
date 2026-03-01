using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Imports.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialImports : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "imports");

            migrationBuilder.CreateTable(
                name: "import_mappings",
                schema: "imports",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    date_column = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    amount_column = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description_column = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_import_mappings", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "import_jobs",
                schema: "imports",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    file_name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    card_id = table.Column<Guid>(type: "uuid", nullable: true),
                    mapping_id = table.Column<Guid>(type: "uuid", nullable: true),
                    source_key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    original_file_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    completed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_import_jobs", x => x.id);
                    table.CheckConstraint("chk_import_dest", "account_id IS NOT NULL OR card_id IS NOT NULL");
                    table.ForeignKey(
                        name: "fk_import_jobs_import_mappings_mapping_id",
                        column: x => x.mapping_id,
                        principalSchema: "imports",
                        principalTable: "import_mappings",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "import_staging",
                schema: "imports",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    job_id = table.Column<Guid>(type: "uuid", nullable: false),
                    row_index = table.Column<int>(type: "integer", nullable: false),
                    occurred_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    description_normalized = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    category_id = table.Column<Guid>(type: "uuid", nullable: true),
                    duplicate_of_id = table.Column<Guid>(type: "uuid", nullable: true),
                    dedup_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    raw_line_json = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_import_staging", x => x.id);
                    table.ForeignKey(
                        name: "fk_import_staging_import_jobs_job_id",
                        column: x => x.job_id,
                        principalSchema: "imports",
                        principalTable: "import_jobs",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_import_staging_import_staging_duplicate_of_id",
                        column: x => x.duplicate_of_id,
                        principalSchema: "imports",
                        principalTable: "import_staging",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "ix_import_jobs_mapping_id",
                schema: "imports",
                table: "import_jobs",
                column: "mapping_id");

            migrationBuilder.CreateIndex(
                name: "ix_import_mappings_tenant_id_source_key",
                schema: "imports",
                table: "import_mappings",
                columns: new[] { "tenant_id", "source_key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_import_staging_duplicate_of_id",
                schema: "imports",
                table: "import_staging",
                column: "duplicate_of_id");

            migrationBuilder.CreateIndex(
                name: "ix_import_staging_job_id_dedup_hash",
                schema: "imports",
                table: "import_staging",
                columns: new[] { "job_id", "dedup_hash" },
                filter: "dedup_hash IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "import_staging",
                schema: "imports");

            migrationBuilder.DropTable(
                name: "import_jobs",
                schema: "imports");

            migrationBuilder.DropTable(
                name: "import_mappings",
                schema: "imports");
        }
    }
}
