using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Tenancy.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTenancyDomainToVerticalSlice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Nenhuma alteração de schema. Migração criada apenas para atualizar o ModelSnapshot
            // após refatoração do Domain para vertical slice (novos namespaces).
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Nenhuma alteração de schema a reverter.
        }
    }
}
