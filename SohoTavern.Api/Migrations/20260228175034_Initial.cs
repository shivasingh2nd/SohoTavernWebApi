using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SohoTavern.Api.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "checklists",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CuratorName = table.Column<string>(type: "text", nullable: false),
                    Date = table.Column<string>(type: "text", nullable: false),
                    OpeningComment = table.Column<string>(type: "text", nullable: false),
                    ClosingComment = table.Column<string>(type: "text", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_checklists", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    password = table.Column<string>(type: "text", nullable: false),
                    role = table.Column<string>(type: "text", nullable: false, defaultValue: "Observer"),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "closing_checks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChecklistId = table.Column<Guid>(type: "uuid", nullable: false),
                    Label = table.Column<string>(type: "text", nullable: false),
                    Yes = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_closing_checks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_closing_checks_checklists_ChecklistId",
                        column: x => x.ChecklistId,
                        principalTable: "checklists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "cooking_entries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChecklistId = table.Column<Guid>(type: "uuid", nullable: false),
                    ItemCooked = table.Column<string>(type: "text", nullable: false),
                    EndCookingTemperature = table.Column<double>(type: "double precision", nullable: false),
                    Time = table.Column<string>(type: "text", nullable: false),
                    ChillingMethod = table.Column<string>(type: "text", nullable: false),
                    ChillingDuration = table.Column<string>(type: "text", nullable: false),
                    EndTemperature = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cooking_entries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_cooking_entries_checklists_ChecklistId",
                        column: x => x.ChecklistId,
                        principalTable: "checklists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "delivery_entries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChecklistId = table.Column<Guid>(type: "uuid", nullable: false),
                    Supplier = table.Column<string>(type: "text", nullable: false),
                    Product = table.Column<string>(type: "text", nullable: false),
                    Time = table.Column<string>(type: "text", nullable: false),
                    Temp = table.Column<double>(type: "double precision", nullable: false),
                    Rejected = table.Column<bool>(type: "boolean", nullable: false),
                    Sign = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_delivery_entries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_delivery_entries_checklists_ChecklistId",
                        column: x => x.ChecklistId,
                        principalTable: "checklists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "dishwasher_entries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChecklistId = table.Column<Guid>(type: "uuid", nullable: false),
                    Period = table.Column<string>(type: "text", nullable: false),
                    Time = table.Column<string>(type: "text", nullable: false),
                    Temp = table.Column<double>(type: "double precision", nullable: false),
                    CleansingOk = table.Column<string>(type: "text", nullable: false),
                    ChemicalSufficient = table.Column<string>(type: "text", nullable: false),
                    Initial = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dishwasher_entries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_dishwasher_entries_checklists_ChecklistId",
                        column: x => x.ChecklistId,
                        principalTable: "checklists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "fridge_entries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChecklistId = table.Column<Guid>(type: "uuid", nullable: false),
                    Time = table.Column<string>(type: "text", nullable: false),
                    Comment = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_fridge_entries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_fridge_entries_checklists_ChecklistId",
                        column: x => x.ChecklistId,
                        principalTable: "checklists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "incident_entries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChecklistId = table.Column<Guid>(type: "uuid", nullable: false),
                    Nature = table.Column<string>(type: "text", nullable: false),
                    Action = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_incident_entries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_incident_entries_checklists_ChecklistId",
                        column: x => x.ChecklistId,
                        principalTable: "checklists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "opening_checks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChecklistId = table.Column<Guid>(type: "uuid", nullable: false),
                    Label = table.Column<string>(type: "text", nullable: false),
                    Yes = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_opening_checks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_opening_checks_checklists_ChecklistId",
                        column: x => x.ChecklistId,
                        principalTable: "checklists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "wastage_entries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChecklistId = table.Column<Guid>(type: "uuid", nullable: false),
                    Item = table.Column<string>(type: "text", nullable: false),
                    Session = table.Column<string>(type: "text", nullable: false),
                    Reason = table.Column<string>(type: "text", nullable: false),
                    Qty = table.Column<string>(type: "text", nullable: false),
                    Sign = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_wastage_entries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_wastage_entries_checklists_ChecklistId",
                        column: x => x.ChecklistId,
                        principalTable: "checklists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "fridge_readings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FridgeEntryId = table.Column<Guid>(type: "uuid", nullable: false),
                    Value = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_fridge_readings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_fridge_readings_fridge_entries_FridgeEntryId",
                        column: x => x.FridgeEntryId,
                        principalTable: "fridge_entries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_checklists_Date_CreatedBy",
                table: "checklists",
                columns: new[] { "Date", "CreatedBy" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_closing_checks_ChecklistId",
                table: "closing_checks",
                column: "ChecklistId");

            migrationBuilder.CreateIndex(
                name: "IX_cooking_entries_ChecklistId",
                table: "cooking_entries",
                column: "ChecklistId");

            migrationBuilder.CreateIndex(
                name: "IX_delivery_entries_ChecklistId",
                table: "delivery_entries",
                column: "ChecklistId");

            migrationBuilder.CreateIndex(
                name: "IX_dishwasher_entries_ChecklistId",
                table: "dishwasher_entries",
                column: "ChecklistId");

            migrationBuilder.CreateIndex(
                name: "IX_fridge_entries_ChecklistId",
                table: "fridge_entries",
                column: "ChecklistId");

            migrationBuilder.CreateIndex(
                name: "IX_fridge_readings_FridgeEntryId",
                table: "fridge_readings",
                column: "FridgeEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_incident_entries_ChecklistId",
                table: "incident_entries",
                column: "ChecklistId");

            migrationBuilder.CreateIndex(
                name: "IX_opening_checks_ChecklistId",
                table: "opening_checks",
                column: "ChecklistId");

            migrationBuilder.CreateIndex(
                name: "IX_users_email",
                table: "users",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_wastage_entries_ChecklistId",
                table: "wastage_entries",
                column: "ChecklistId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "closing_checks");

            migrationBuilder.DropTable(
                name: "cooking_entries");

            migrationBuilder.DropTable(
                name: "delivery_entries");

            migrationBuilder.DropTable(
                name: "dishwasher_entries");

            migrationBuilder.DropTable(
                name: "fridge_readings");

            migrationBuilder.DropTable(
                name: "incident_entries");

            migrationBuilder.DropTable(
                name: "opening_checks");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "wastage_entries");

            migrationBuilder.DropTable(
                name: "fridge_entries");

            migrationBuilder.DropTable(
                name: "checklists");
        }
    }
}
