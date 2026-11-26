using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoldTwice.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261126113926_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Organizers",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Siret = table.Column<string>(type: "nvarchar(14)", maxLength: 14, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Organizers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Events",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                Location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                OrganizerId = table.Column<long>(type: "bigint", nullable: false),
                Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Events", x => x.Id);
                table.ForeignKey(
                    name: "FK_Events_Organizers_OrganizerId",
                    column: x => x.OrganizerId,
                    principalTable: "Organizers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PromoCodes",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                DiscountPercent = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                MaxUses = table.Column<int>(type: "int", nullable: false),
                UsesCount = table.Column<int>(type: "int", nullable: false),
                ValidFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                ValidUntil = table.Column<DateTime>(type: "datetime2", nullable: false),
                OrganizerId = table.Column<long>(type: "bigint", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PromoCodes", x => x.Id);
                table.ForeignKey(
                    name: "FK_PromoCodes_Organizers_OrganizerId",
                    column: x => x.OrganizerId,
                    principalTable: "Organizers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                OrganizerId = table.Column<long>(type: "bigint", nullable: true),
                Role = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
                table.ForeignKey(
                    name: "FK_Users_Organizers_OrganizerId",
                    column: x => x.OrganizerId,
                    principalTable: "Organizers",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "TicketCategories",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                Price = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                Quota = table.Column<int>(type: "int", nullable: false),
                EventId = table.Column<long>(type: "bigint", nullable: false),
                SalesStart = table.Column<DateTime>(type: "datetime2", nullable: false),
                SalesEnd = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TicketCategories", x => x.Id);
                table.ForeignKey(
                    name: "FK_TicketCategories_Events_EventId",
                    column: x => x.EventId,
                    principalTable: "Events",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Orders",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Amount = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                UserId = table.Column<long>(type: "bigint", nullable: false),
                Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                PaymentReference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                PromoCodeId = table.Column<long>(type: "bigint", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Orders", x => x.Id);
                table.ForeignKey(
                    name: "FK_Orders_PromoCodes_PromoCodeId",
                    column: x => x.PromoCodeId,
                    principalTable: "PromoCodes",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Orders_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Tickets",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Code = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                HolderName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                PricePaid = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                UsedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                OrderId = table.Column<long>(type: "bigint", nullable: false),
                TicketCategoryId = table.Column<long>(type: "bigint", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Tickets", x => x.Id);
                table.ForeignKey(
                    name: "FK_Tickets_Orders_OrderId",
                    column: x => x.OrderId,
                    principalTable: "Orders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Tickets_TicketCategories_TicketCategoryId",
                    column: x => x.TicketCategoryId,
                    principalTable: "TicketCategories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Events_OrganizerId",
            table: "Events",
            column: "OrganizerId");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_PaymentReference",
            table: "Orders",
            column: "PaymentReference",
            unique: true,
            filter: "[PaymentReference] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_PromoCodeId",
            table: "Orders",
            column: "PromoCodeId");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_UserId",
            table: "Orders",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_PromoCodes_OrganizerId_Code",
            table: "PromoCodes",
            columns: new[] { "OrganizerId", "Code" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_TicketCategories_EventId",
            table: "TicketCategories",
            column: "EventId");

        migrationBuilder.CreateIndex(
            name: "IX_Tickets_Code",
            table: "Tickets",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Tickets_OrderId",
            table: "Tickets",
            column: "OrderId");

        migrationBuilder.CreateIndex(
            name: "IX_Tickets_TicketCategoryId",
            table: "Tickets",
            column: "TicketCategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Email",
            table: "Users",
            column: "Email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Users_OrganizerId",
            table: "Users",
            column: "OrganizerId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Tickets");

        migrationBuilder.DropTable(
            name: "Orders");

        migrationBuilder.DropTable(
            name: "TicketCategories");

        migrationBuilder.DropTable(
            name: "PromoCodes");

        migrationBuilder.DropTable(
            name: "Users");

        migrationBuilder.DropTable(
            name: "Events");

        migrationBuilder.DropTable(
            name: "Organizers");
    }
}
