using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sentinel.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261213170153_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "workspaces",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                issuer = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                subject = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                digest_time = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                time_zone_id = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                deleted_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_workspaces", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "api_keys",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                workspace_id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                key_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                key_prefix = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                last_used_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                revoked_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                deleted_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_api_keys", x => x.id);
                table.ForeignKey(
                    name: "fk_api_keys_workspaces_workspace_id",
                    column: x => x.workspace_id,
                    principalTable: "workspaces",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "collections",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                workspace_id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                deleted_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_collections", x => x.id);
                table.ForeignKey(
                    name: "fk_collections_workspaces_workspace_id",
                    column: x => x.workspace_id,
                    principalTable: "workspaces",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "searches",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                workspace_id = table.Column<Guid>(type: "uuid", nullable: false),
                collection_id = table.Column<Guid>(type: "uuid", nullable: true),
                name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                keywords = table.Column<List<string>>(type: "text[]", nullable: false),
                excluded_terms = table.Column<List<string>>(type: "text[]", nullable: false),
                price_drop_threshold_percent = table.Column<decimal>(type: "numeric(9,4)", precision: 9, scale: 4, nullable: false),
                price_drop_threshold_amount = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                threshold_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                run_interval = table.Column<TimeSpan>(type: "interval", nullable: false),
                status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                last_run_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                deleted_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_searches", x => x.id);
                table.ForeignKey(
                    name: "fk_searches_collections_collection_id",
                    column: x => x.collection_id,
                    principalTable: "collections",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_searches_workspaces_workspace_id",
                    column: x => x.workspace_id,
                    principalTable: "workspaces",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "listings",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                search_id = table.Column<Guid>(type: "uuid", nullable: false),
                provider = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                external_id = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                title = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false),
                url = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                current_price = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: true),
                currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                state = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                first_seen_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                last_seen_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ended_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                deleted_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_listings", x => x.id);
                table.ForeignKey(
                    name: "fk_listings_searches_search_id",
                    column: x => x.search_id,
                    principalTable: "searches",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "price_histories",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                listing_id = table.Column<Guid>(type: "uuid", nullable: false),
                price = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                observed_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                deleted_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_price_histories", x => x.id);
                table.ForeignKey(
                    name: "fk_price_histories_listings_listing_id",
                    column: x => x.listing_id,
                    principalTable: "listings",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "ix_api_keys_is_deleted",
            table: "api_keys",
            column: "is_deleted");

        migrationBuilder.CreateIndex(
            name: "ix_api_keys_key_hash",
            table: "api_keys",
            column: "key_hash",
            unique: true,
            filter: "is_deleted = false");

        migrationBuilder.CreateIndex(
            name: "ix_api_keys_workspace_id",
            table: "api_keys",
            column: "workspace_id");

        migrationBuilder.CreateIndex(
            name: "ix_collections_is_deleted",
            table: "collections",
            column: "is_deleted");

        migrationBuilder.CreateIndex(
            name: "ix_collections_workspace_id_name",
            table: "collections",
            columns: new[] { "workspace_id", "name" },
            unique: true,
            filter: "is_deleted = false");

        migrationBuilder.CreateIndex(
            name: "ix_listings_is_deleted",
            table: "listings",
            column: "is_deleted");

        migrationBuilder.CreateIndex(
            name: "ix_listings_search_id_provider_external_id",
            table: "listings",
            columns: new[] { "search_id", "provider", "external_id" },
            unique: true,
            filter: "is_deleted = false");

        migrationBuilder.CreateIndex(
            name: "ix_listings_search_id_state",
            table: "listings",
            columns: new[] { "search_id", "state" });

        migrationBuilder.CreateIndex(
            name: "ix_price_histories_is_deleted",
            table: "price_histories",
            column: "is_deleted");

        migrationBuilder.CreateIndex(
            name: "ix_price_histories_listing_id_observed_at_utc",
            table: "price_histories",
            columns: new[] { "listing_id", "observed_at_utc" });

        migrationBuilder.CreateIndex(
            name: "ix_searches_collection_id",
            table: "searches",
            column: "collection_id");

        migrationBuilder.CreateIndex(
            name: "ix_searches_is_deleted",
            table: "searches",
            column: "is_deleted");

        migrationBuilder.CreateIndex(
            name: "ix_searches_workspace_id_status",
            table: "searches",
            columns: new[] { "workspace_id", "status" });

        migrationBuilder.CreateIndex(
            name: "ix_workspaces_is_deleted",
            table: "workspaces",
            column: "is_deleted");

        migrationBuilder.CreateIndex(
            name: "ix_workspaces_issuer_subject",
            table: "workspaces",
            columns: new[] { "issuer", "subject" },
            unique: true,
            filter: "is_deleted = false");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "api_keys");

        migrationBuilder.DropTable(
            name: "price_histories");

        migrationBuilder.DropTable(
            name: "listings");

        migrationBuilder.DropTable(
            name: "searches");

        migrationBuilder.DropTable(
            name: "collections");

        migrationBuilder.DropTable(
            name: "workspaces");
    }
}
