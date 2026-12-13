using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RetailLoyalty.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261213201302_Slice4Purchases : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "import_batches",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                CustomerId = table.Column<Guid>(type: "uuid", nullable: false),
                SourceLabel = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                IdempotencyKey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                RowsAccepted = table.Column<int>(type: "integer", nullable: false),
                RowsRejected = table.Column<int>(type: "integer", nullable: false),
                PurchasesImported = table.Column<int>(type: "integer", nullable: false),
                PurchasesSkipped = table.Column<int>(type: "integer", nullable: false),
                StartedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                FinishedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_import_batches", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "purchases",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                CustomerId = table.Column<Guid>(type: "uuid", nullable: false),
                RetailerId = table.Column<Guid>(type: "uuid", nullable: false),
                StoreId = table.Column<Guid>(type: "uuid", nullable: true),
                ExternalReference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                OccurredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                SourceLabel = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                ImportedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Total = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_purchases", x => x.Id);
                table.ForeignKey(
                    name: "FK_purchases_retailers_RetailerId",
                    column: x => x.RetailerId,
                    principalTable: "retailers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_purchases_stores_StoreId",
                    column: x => x.StoreId,
                    principalTable: "stores",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "import_batch_issues",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ImportBatchId = table.Column<Guid>(type: "uuid", nullable: false),
                LineNumber = table.Column<int>(type: "integer", nullable: false),
                Reason = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_import_batch_issues", x => x.Id);
                table.ForeignKey(
                    name: "FK_import_batch_issues_import_batches_ImportBatchId",
                    column: x => x.ImportBatchId,
                    principalTable: "import_batches",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "purchase_items",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                PurchaseId = table.Column<Guid>(type: "uuid", nullable: false),
                RawDescription = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Gtin = table.Column<string>(type: "character varying(14)", maxLength: 14, nullable: true),
                CanonicalProductId = table.Column<Guid>(type: "uuid", nullable: true),
                Quantity = table.Column<int>(type: "integer", nullable: false),
                UnitPrice = table.Column<decimal>(type: "numeric(12,4)", precision: 12, scale: 4, nullable: false),
                LineTotal = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_purchase_items", x => x.Id);
                table.ForeignKey(
                    name: "FK_purchase_items_canonical_products_CanonicalProductId",
                    column: x => x.CanonicalProductId,
                    principalTable: "canonical_products",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_purchase_items_purchases_PurchaseId",
                    column: x => x.PurchaseId,
                    principalTable: "purchases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_import_batch_issues_ImportBatchId",
            table: "import_batch_issues",
            column: "ImportBatchId");

        migrationBuilder.CreateIndex(
            name: "IX_import_batches_CustomerId_SourceLabel_IdempotencyKey",
            table: "import_batches",
            columns: new[] { "CustomerId", "SourceLabel", "IdempotencyKey" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_purchase_items_CanonicalProductId",
            table: "purchase_items",
            column: "CanonicalProductId");

        migrationBuilder.CreateIndex(
            name: "IX_purchase_items_PurchaseId",
            table: "purchase_items",
            column: "PurchaseId");

        migrationBuilder.CreateIndex(
            name: "IX_purchases_CustomerId_ExternalReference",
            table: "purchases",
            columns: new[] { "CustomerId", "ExternalReference" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_purchases_CustomerId_OccurredAt",
            table: "purchases",
            columns: new[] { "CustomerId", "OccurredAt" });

        migrationBuilder.CreateIndex(
            name: "IX_purchases_RetailerId",
            table: "purchases",
            column: "RetailerId");

        migrationBuilder.CreateIndex(
            name: "IX_purchases_StoreId",
            table: "purchases",
            column: "StoreId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "import_batch_issues");

        migrationBuilder.DropTable(
            name: "purchase_items");

        migrationBuilder.DropTable(
            name: "import_batches");

        migrationBuilder.DropTable(
            name: "purchases");
    }
}
