using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RetailLoyalty.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261213205922_Slice5Insights : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "insight_dismissals",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                CustomerId = table.Column<Guid>(type: "uuid", nullable: false),
                CanonicalProductId = table.Column<Guid>(type: "uuid", nullable: false),
                DismissedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_insight_dismissals", x => x.Id);
                table.ForeignKey(
                    name: "FK_insight_dismissals_canonical_products_CanonicalProductId",
                    column: x => x.CanonicalProductId,
                    principalTable: "canonical_products",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_insight_dismissals_CanonicalProductId",
            table: "insight_dismissals",
            column: "CanonicalProductId");

        migrationBuilder.CreateIndex(
            name: "IX_insight_dismissals_CustomerId_CanonicalProductId",
            table: "insight_dismissals",
            columns: new[] { "CustomerId", "CanonicalProductId" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "insight_dismissals");
    }
}
