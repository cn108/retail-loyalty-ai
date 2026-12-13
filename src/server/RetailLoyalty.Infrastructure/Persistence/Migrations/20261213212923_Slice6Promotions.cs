using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RetailLoyalty.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261213212923_Slice6Promotions : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "promotions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                RetailerId = table.Column<Guid>(type: "uuid", nullable: false),
                Title = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                Terms = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: false),
                Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                DiscountType = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                DiscountValue = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                StartsAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                EndsAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                MinimumQuantity = table.Column<int>(type: "integer", nullable: false),
                MemberOnly = table.Column<bool>(type: "boolean", nullable: false),
                Stackable = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_promotions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "promotion_products",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                PromotionId = table.Column<Guid>(type: "uuid", nullable: false),
                CanonicalProductId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_promotion_products", x => x.Id);
                table.ForeignKey(
                    name: "FK_promotion_products_canonical_products_CanonicalProductId",
                    column: x => x.CanonicalProductId,
                    principalTable: "canonical_products",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_promotion_products_promotions_PromotionId",
                    column: x => x.PromotionId,
                    principalTable: "promotions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_promotion_products_CanonicalProductId",
            table: "promotion_products",
            column: "CanonicalProductId");

        migrationBuilder.CreateIndex(
            name: "IX_promotion_products_PromotionId_CanonicalProductId",
            table: "promotion_products",
            columns: new[] { "PromotionId", "CanonicalProductId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_promotions_RetailerId_EndsAt",
            table: "promotions",
            columns: new[] { "RetailerId", "EndsAt" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "promotion_products");

        migrationBuilder.DropTable(
            name: "promotions");
    }
}
