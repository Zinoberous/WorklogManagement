using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WorklogManagement.Migrations.Migrations;

/// <inheritdoc />
public partial class _20261218150832_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterDatabase()
            .Annotation("Npgsql:CollationDefinition:db_search", "und-u-ks-level2,und-u-ks-level2,icu,False")
            .Annotation("Npgsql:CollationSchemasResolved", true);

        migrationBuilder.CreateTable(
            name: "AbsenceType",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbsenceType", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "TicketStatus",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TicketStatus", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "WorkTimeType",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkTimeType", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Absence",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                AbsenceTypeId = table.Column<int>(type: "integer", nullable: false),
                Date = table.Column<DateOnly>(type: "date", nullable: false),
                DurationSeconds = table.Column<int>(type: "integer", nullable: false),
                Note = table.Column<string>(type: "text", nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Absence", x => x.Id);
                table.ForeignKey(
                    name: "FK_Absence_AbsenceType_AbsenceTypeId",
                    column: x => x.AbsenceTypeId,
                    principalTable: "AbsenceType",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "Ticket",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                RefId = table.Column<int>(type: "integer", nullable: true),
                Title = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false, collation: "db_search"),
                Description = table.Column<string>(type: "text", nullable: true, collation: "db_search"),
                TicketStatusId = table.Column<int>(type: "integer", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Ticket", x => x.Id);
                table.ForeignKey(
                    name: "FK_Ticket_TicketStatus_TicketStatusId",
                    column: x => x.TicketStatusId,
                    principalTable: "TicketStatus",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Ticket_Ticket_RefId",
                    column: x => x.RefId,
                    principalTable: "Ticket",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "WorkTime",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                WorkTimeTypeId = table.Column<int>(type: "integer", nullable: false),
                Date = table.Column<DateOnly>(type: "date", nullable: false),
                ExpectedSeconds = table.Column<int>(type: "integer", nullable: false),
                ActualSeconds = table.Column<int>(type: "integer", nullable: false),
                Note = table.Column<string>(type: "text", nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkTime", x => x.Id);
                table.ForeignKey(
                    name: "FK_WorkTime_WorkTimeType_WorkTimeTypeId",
                    column: x => x.WorkTimeTypeId,
                    principalTable: "WorkTimeType",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "TicketAttachment",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                TicketId = table.Column<int>(type: "integer", nullable: false),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Comment = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TicketAttachment", x => x.Id);
                table.ForeignKey(
                    name: "FK_TicketAttachment_Ticket_TicketId",
                    column: x => x.TicketId,
                    principalTable: "Ticket",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "TicketStatusLog",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                TicketId = table.Column<int>(type: "integer", nullable: false),
                TicketStatusId = table.Column<int>(type: "integer", nullable: false),
                StartedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                Note = table.Column<string>(type: "text", nullable: true),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TicketStatusLog", x => x.Id);
                table.ForeignKey(
                    name: "FK_TicketStatusLog_TicketStatus_TicketStatusId",
                    column: x => x.TicketStatusId,
                    principalTable: "TicketStatus",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_TicketStatusLog_Ticket_TicketId",
                    column: x => x.TicketId,
                    principalTable: "Ticket",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Worklog",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                TicketId = table.Column<int>(type: "integer", nullable: false),
                Date = table.Column<DateOnly>(type: "date", nullable: false),
                TimeSpentSeconds = table.Column<int>(type: "integer", nullable: false),
                Description = table.Column<string>(type: "text", nullable: true, collation: "db_search"),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Worklog", x => x.Id);
                table.ForeignKey(
                    name: "FK_Worklog_Ticket_TicketId",
                    column: x => x.TicketId,
                    principalTable: "Ticket",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "WorklogAttachment",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                WorklogId = table.Column<int>(type: "integer", nullable: false),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                Comment = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorklogAttachment", x => x.Id);
                table.ForeignKey(
                    name: "FK_WorklogAttachment_Worklog_WorklogId",
                    column: x => x.WorklogId,
                    principalTable: "Worklog",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "AbsenceType",
            columns: new[] { "Id", "Name" },
            values: new object[,]
            {
                { 1, "Holiday" },
                { 2, "Vacation" },
                { 3, "Ill" }
            });

        migrationBuilder.InsertData(
            table: "TicketStatus",
            columns: new[] { "Id", "Name" },
            values: new object[,]
            {
                { 1, "Todo" },
                { 2, "Running" },
                { 3, "Paused" },
                { 4, "Blocked" },
                { 5, "Done" },
                { 6, "Canceled" },
                { 7, "Continuous" },
                { 8, "WithColleague" }
            });

        migrationBuilder.InsertData(
            table: "WorkTimeType",
            columns: new[] { "Id", "Name" },
            values: new object[,]
            {
                { 1, "Office" },
                { 2, "Mobile" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Absence_AbsenceTypeId",
            table: "Absence",
            column: "AbsenceTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_AbsenceType_Name",
            table: "AbsenceType",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Ticket_RefId",
            table: "Ticket",
            column: "RefId");

        migrationBuilder.CreateIndex(
            name: "IX_Ticket_TicketStatusId",
            table: "Ticket",
            column: "TicketStatusId");

        migrationBuilder.CreateIndex(
            name: "IX_TicketAttachment_TicketId_Name",
            table: "TicketAttachment",
            columns: new[] { "TicketId", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_TicketStatus_Name",
            table: "TicketStatus",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_TicketStatusLog_TicketId",
            table: "TicketStatusLog",
            column: "TicketId");

        migrationBuilder.CreateIndex(
            name: "IX_TicketStatusLog_TicketStatusId",
            table: "TicketStatusLog",
            column: "TicketStatusId");

        migrationBuilder.CreateIndex(
            name: "IX_Worklog_TicketId",
            table: "Worklog",
            column: "TicketId");

        migrationBuilder.CreateIndex(
            name: "IX_WorklogAttachment_WorklogId_Name",
            table: "WorklogAttachment",
            columns: new[] { "WorklogId", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_WorkTime_WorkTimeTypeId",
            table: "WorkTime",
            column: "WorkTimeTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_WorkTimeType_Name",
            table: "WorkTimeType",
            column: "Name",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Absence");

        migrationBuilder.DropTable(
            name: "TicketAttachment");

        migrationBuilder.DropTable(
            name: "TicketStatusLog");

        migrationBuilder.DropTable(
            name: "WorklogAttachment");

        migrationBuilder.DropTable(
            name: "WorkTime");

        migrationBuilder.DropTable(
            name: "AbsenceType");

        migrationBuilder.DropTable(
            name: "Worklog");

        migrationBuilder.DropTable(
            name: "WorkTimeType");

        migrationBuilder.DropTable(
            name: "Ticket");

        migrationBuilder.DropTable(
            name: "TicketStatus");

        migrationBuilder.AlterDatabase()
            .OldAnnotation("Npgsql:CollationDefinition:db_search", "und-u-ks-level2,und-u-ks-level2,icu,False")
            .OldAnnotation("Npgsql:CollationSchemasResolved", true);
    }
}
