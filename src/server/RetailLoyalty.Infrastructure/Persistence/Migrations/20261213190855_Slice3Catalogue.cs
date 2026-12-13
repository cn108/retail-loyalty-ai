using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RetailLoyalty.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261213190855_Slice3Catalogue : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "canonical_products",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Gtin = table.Column<string>(type: "character varying(14)", maxLength: 14, nullable: false),
                Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Brand = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                Category = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                Unit = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_canonical_products", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "stores",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                RetailerId = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                Town = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                IsSimulated = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_stores", x => x.Id);
                table.ForeignKey(
                    name: "FK_stores_retailers_RetailerId",
                    column: x => x.RetailerId,
                    principalTable: "retailers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "retailer_listings",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                RetailerId = table.Column<Guid>(type: "uuid", nullable: false),
                Gtin = table.Column<string>(type: "character varying(14)", maxLength: 14, nullable: false),
                Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Brand = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                Category = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                Unit = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                Price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                MatchMethod = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                MatchConfidence = table.Column<int>(type: "integer", nullable: false),
                MatchState = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                CanonicalProductId = table.Column<Guid>(type: "uuid", nullable: false),
                SourceLabel = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                SourceTimestamp = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_retailer_listings", x => x.Id);
                table.ForeignKey(
                    name: "FK_retailer_listings_canonical_products_CanonicalProductId",
                    column: x => x.CanonicalProductId,
                    principalTable: "canonical_products",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_retailer_listings_retailers_RetailerId",
                    column: x => x.RetailerId,
                    principalTable: "retailers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_canonical_products_Gtin",
            table: "canonical_products",
            column: "Gtin",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_retailer_listings_CanonicalProductId",
            table: "retailer_listings",
            column: "CanonicalProductId");

        migrationBuilder.CreateIndex(
            name: "IX_retailer_listings_RetailerId_Gtin",
            table: "retailer_listings",
            columns: new[] { "RetailerId", "Gtin" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_retailer_listings_RetailerId_Name",
            table: "retailer_listings",
            columns: new[] { "RetailerId", "Name" });

        migrationBuilder.CreateIndex(
            name: "IX_stores_RetailerId_Name",
            table: "stores",
            columns: new[] { "RetailerId", "Name" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "retailer_listings");

        migrationBuilder.DropTable(
            name: "stores");

        migrationBuilder.DropTable(
            name: "canonical_products");
    }
}
