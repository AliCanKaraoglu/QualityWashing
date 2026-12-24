using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations.Ms
{
    /// <inheritdoc />
    public partial class AddQualityWashingTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Defects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DefectName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDefect = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    Section = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ColorCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Defects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Machines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MachineName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MachineType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Machines", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModelName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FabricType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QualityControlDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QualityControlId = table.Column<int>(type: "int", nullable: false),
                    DefectId = table.Column<int>(type: "int", nullable: false),
                    CreatedUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QualityControlDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QualityControls",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Section = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    WashingMachineId = table.Column<int>(type: "int", nullable: false),
                    DryingMachineId = table.Column<int>(type: "int", nullable: false),
                    SqueezingMachineId = table.Column<int>(type: "int", nullable: false),
                    MachineOperatorId = table.Column<int>(type: "int", nullable: false),
                    SectionManagerId = table.Column<int>(type: "int", nullable: false),
                    TotalProductCount = table.Column<int>(type: "int", nullable: false),
                    TarpaulinNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsNightShift = table.Column<bool>(type: "bit", nullable: false),
                    DurationSeconds = table.Column<int>(type: "int", nullable: false),
                    ManagerEvaluation = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Decision = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResultStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsFinished = table.Column<bool>(type: "bit", nullable: false),
                    CreatedUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QualityControls", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "Languages",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 421, DateTimeKind.Local).AddTicks(8645), new DateTime(2026, 12, 24, 13, 20, 6, 421, DateTimeKind.Local).AddTicks(8656) });

            migrationBuilder.UpdateData(
                table: "Languages",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 421, DateTimeKind.Local).AddTicks(8660), new DateTime(2026, 12, 24, 13, 20, 6, 421, DateTimeKind.Local).AddTicks(8660) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5381), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5388) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5393), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5393) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5396), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5396) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5399), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5399) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5401), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5401) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5405), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5405) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5455), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5456) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5458), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5459) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5460), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5461) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5464), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5464) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5466), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5467) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5468), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5469) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5470), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5471) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5472), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5473) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5474), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5475) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5476), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5477) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5478), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5479) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5482), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5482) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5484), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5485) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5486), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5487) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5488), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5489) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5490), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5491) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5492), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5493) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5495), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5495) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5497), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5497) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5499), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5499) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5501), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5501) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5503), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5503) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5505), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5505) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5507), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5507) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5509), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5509) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5511), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5511) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5513), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5513) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5516), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5516) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5518), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5518) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5520), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5520) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5522), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5523) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5524), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5525) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5526), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5526) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5528), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5528) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5530), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5530) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5532), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5533) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5534), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5535) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5536), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5537) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5538), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5539) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5540), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5541) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5542), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5543) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5544), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5545) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5546), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5547) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5548), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5549) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5550), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5551) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5552), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5553) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5554), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5555) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5556), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5557) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5558), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5559) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5560), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5561) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5562), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5563) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5564), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5565) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5566), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5567) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5568), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5569) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5570), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5571) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5574), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5574) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5576), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5576) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5578), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5578) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5580), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5580) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5583), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5584) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5586), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5586) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5588), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5588) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5590), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5590) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5592), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5592) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5594), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5594) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5596), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5596) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5598), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5598) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5600), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5600) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5602), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5602) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5604), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5604) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5606), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5607) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5608), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5609) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5610), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5611) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5612), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5613) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5614), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5615) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5616), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5617) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5618), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5619) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5620), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5621) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5622), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5623) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5624), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5625) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5627), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5628) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5629), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5630) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5631), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5632) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5633), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5634) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5636), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5636) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5678), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5679) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5681), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5682) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 94,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5683), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5684) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 95,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5685), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5686) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 96,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5688), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5688) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 97,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5690), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5690) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 98,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5692), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5692) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 99,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5694), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5694) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 100,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5696), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5696) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5698), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5698) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5700), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5700) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5702), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5702) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5704), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5704) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5706), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5706) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5708), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5708) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5710), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5710) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5712), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5712) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5714), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5714) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5716), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5716) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5718), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5718) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5720), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5720) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5722), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5722) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5724), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5724) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5726), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5726) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5728), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5728) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5730), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5730) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 118,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5732), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5732) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 119,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5734), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5734) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 120,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5736), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5736) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 121,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5738), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5738) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 122,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5740), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5740) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 123,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5742), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5742) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 124,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5744), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5744) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 125,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5746), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5746) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 126,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5748), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5749) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 127,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5750), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5751) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 128,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5752), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5753) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 129,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5754), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5755) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 130,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5759), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5759) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 131,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5761), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5761) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 132,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5763), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5763) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 133,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5765), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5765) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 134,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5767), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5767) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 135,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5769), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5769) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 136,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5771), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5771) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 137,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5773), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5773) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 138,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5775), new DateTime(2026, 12, 24, 13, 20, 6, 422, DateTimeKind.Local).AddTicks(5775) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Defects");

            migrationBuilder.DropTable(
                name: "Machines");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "QualityControlDetails");

            migrationBuilder.DropTable(
                name: "QualityControls");

            migrationBuilder.UpdateData(
                table: "Languages",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(202), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(212) });

            migrationBuilder.UpdateData(
                table: "Languages",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(214), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(214) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9268), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9271) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9278), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9278) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9279), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9280) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9281), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9281) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9282), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9282) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9283), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9284) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9284), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9285) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9286), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9286) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9287), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9287) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9289), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9289) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9291), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9291) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9292), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9292) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9293), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9293) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9294), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9294) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9295), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9296) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9296), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9297) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9298), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9298) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9299), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9299) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9300), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9300) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9301), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9302) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9302), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9303) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9304), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9304) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9305), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9305) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9306), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9306) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9307), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9307) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9308), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9308) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9309), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9310) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9310), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9311) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9342), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9343) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9344), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9345) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9346), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9346) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9347), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9347) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9348), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9348) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9349), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9350) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9351), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9351) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9352), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9352) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9353), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9353) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9354), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9354) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9355), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9355) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9356), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9356) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9357), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9357) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9358), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9359) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9359), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9360) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9361), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9361) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9362), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9362) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9363), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9363) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9364), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9364) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9365), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9365) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9366), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9366) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9367), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9368) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9368), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9369) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9370), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9370) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9371), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9371) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9372), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9372) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9373), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9373) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9374), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9374) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9375), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9375) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9376), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9377) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9377), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9378) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9379), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9379) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9380), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9380) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9381), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9381) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9382), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9382) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9383), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9383) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9384), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9384) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9386), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9386) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9387), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9387) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9388), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9388) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9389), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9389) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9390), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9391) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9391), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9392) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9393), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9393) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9394), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9394) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9395), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9395) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9396), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9396) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9397), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9397) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9398), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9398) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9399), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9399) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9400), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9401) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9401), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9402) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9402), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9403) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9404), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9404) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9405), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9405) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9406), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9406) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9407), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9407) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9408), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9408) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9409), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9409) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9410), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9410) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9411), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9412) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9412), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9413) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9413), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9414) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9415), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9415) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9416), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9416) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 94,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9417), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9417) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 95,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9418), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9418) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 96,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9419), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9419) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 97,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9420), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9420) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 98,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9421), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9421) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 99,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9422), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9423) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 100,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9423), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9424) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9424), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9425) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9426), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9426) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9427), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9427) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9428), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9428) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9429), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9429) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9430), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9430) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9431), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9431) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9432), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9432) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9433), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9433) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9434), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9435) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9435), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9436) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9436), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9437) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9438), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9438) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9440), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9440) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9441), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9441) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9442), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9442) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9443), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9444) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 118,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9444), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9445) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 119,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9445), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9446) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 120,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9447), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9447) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 121,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9474), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9475) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 122,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9476), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9476) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 123,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9477), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9477) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 124,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9478), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9479) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 125,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9479), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9480) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 126,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9480), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9481) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 127,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9482), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9482) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 128,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9483), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9483) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 129,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9484), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9484) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 130,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9486), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9486) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 131,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9487), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9487) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 132,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9488), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9488) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 133,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9489), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9489) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 134,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9490), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9490) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 135,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9491), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9491) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 136,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9492), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9493) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 137,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9493), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9494) });

            migrationBuilder.UpdateData(
                table: "Translates",
                keyColumn: "Id",
                keyValue: 138,
                columns: new[] { "CreatedDate", "LastUpdatedDate" },
                values: new object[] { new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9495), new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9495) });
        }
    }
}
