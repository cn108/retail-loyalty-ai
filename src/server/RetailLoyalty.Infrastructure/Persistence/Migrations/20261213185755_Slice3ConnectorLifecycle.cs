using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RetailLoyalty.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261213185755_Slice3ConnectorLifecycle : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "connector_runs",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                RetailerId = table.Column<Guid>(type: "uuid", nullable: false),
                ConnectorKey = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                Outcome = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                StartedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                FinishedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ItemCount = table.Column<int>(type: "integer", nullable: false),
                FailureReason = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: true),
                SafeToRetry = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_connector_runs", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "retailer_connections",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                RetailerId = table.Column<Guid>(type: "uuid", nullable: false),
                ConnectorKey = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                State = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                IsSimulated = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                LastConnectedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                LastDisconnectedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                LastRefreshAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                LastError = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_retailer_connections", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_connector_runs_RetailerId_ConnectorKey_StartedAt",
            table: "connector_runs",
            columns: new[] { "RetailerId", "ConnectorKey", "StartedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_retailer_connections_RetailerId_ConnectorKey",
            table: "retailer_connections",
            columns: new[] { "RetailerId", "ConnectorKey" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "connector_runs");

        migrationBuilder.DropTable(
            name: "retailer_connections");
    }
}
