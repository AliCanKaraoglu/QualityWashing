using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DataAccess.Migrations.Ms
{
    /// <inheritdoc />
    public partial class AddBaseEntityColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GroupClaims",
                columns: table => new
                {
                    GroupId = table.Column<int>(type: "int", nullable: false),
                    ClaimId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupClaims", x => new { x.GroupId, x.ClaimId });
                });

            migrationBuilder.CreateTable(
                name: "Groups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Groups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Languages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreatedUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Languages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Logs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MessageTemplate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Level = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TimeStamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Exception = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Logs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MobileLogins",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Provider = table.Column<int>(type: "int", nullable: false),
                    ExternalUserId = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Code = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    SendDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsSend = table.Column<bool>(type: "bit", nullable: false),
                    IsUsed = table.Column<bool>(type: "bit", nullable: false),
                    CreatedUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MobileLogins", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OperationClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Alias = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperationClaims", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Translates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LangId = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Translates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserClaims",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ClaimId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserClaims", x => new { x.UserId, x.ClaimId });
                });

            migrationBuilder.CreateTable(
                name: "UserGroups",
                columns: table => new
                {
                    GroupId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserGroups", x => new { x.UserId, x.GroupId });
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CitizenId = table.Column<long>(type: "bigint", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RefreshToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobilePhones = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    RecordDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    UpdateContactDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PasswordSalt = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    PasswordHash = table.Column<byte[]>(type: "varbinary(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.InsertData(
                table: "Languages",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUserId", "IsDeleted", "LastUpdatedDate", "LastUpdatedUserId", "Name", "Status" },
                values: new object[,]
                {
                    { 1, "tr-TR", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(202), 0, false, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(212), 0, "Türkçe", true },
                    { 2, "en-US", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(214), 0, false, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(214), 0, "English", true }
                });

            migrationBuilder.InsertData(
                table: "Translates",
                columns: new[] { "Id", "Code", "CreatedDate", "CreatedUserId", "IsDeleted", "LangId", "LastUpdatedDate", "LastUpdatedUserId", "Status", "Value" },
                values: new object[,]
                {
                    { 1, "Login", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9268), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9271), 0, true, "Giriş" },
                    { 2, "Email", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9278), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9278), 0, true, "E posta" },
                    { 3, "Password", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9279), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9280), 0, true, "Parola" },
                    { 4, "Update", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9281), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9281), 0, true, "Güncelle" },
                    { 5, "Delete", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9282), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9282), 0, true, "Sil" },
                    { 6, "UsersGroups", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9283), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9284), 0, true, "Kullanıcının Grupları" },
                    { 7, "UsersClaims", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9284), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9285), 0, true, "Kullanıcının Yetkileri" },
                    { 8, "Create", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9286), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9286), 0, true, "Yeni" },
                    { 9, "Users", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9287), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9287), 0, true, "Kullanıcılar" },
                    { 10, "Groups", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9289), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9289), 0, true, "Gruplar" },
                    { 11, "Login", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9291), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9291), 0, true, "Login" },
                    { 12, "Email", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9292), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9292), 0, true, "Email" },
                    { 13, "Password", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9293), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9293), 0, true, "Password" },
                    { 14, "Update", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9294), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9294), 0, true, "Update" },
                    { 15, "Delete", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9295), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9296), 0, true, "Delete" },
                    { 16, "UsersGroups", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9296), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9297), 0, true, "User's Groups" },
                    { 17, "UsersClaims", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9298), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9298), 0, true, "User's Claims" },
                    { 18, "Create", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9299), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9299), 0, true, "Create" },
                    { 19, "Users", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9300), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9300), 0, true, "Users" },
                    { 20, "Groups", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9301), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9302), 0, true, "Groups" },
                    { 21, "OperationClaim", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9302), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9303), 0, true, "Operasyon Yetkileri" },
                    { 22, "OperationClaim", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9304), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9304), 0, true, "Operation Claim" },
                    { 23, "Languages", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9305), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9305), 0, true, "Diller" },
                    { 24, "Languages", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9306), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9306), 0, true, "Languages" },
                    { 25, "TranslateWords", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9307), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9307), 0, true, "Dil Çevirileri" },
                    { 26, "TranslateWords", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9308), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9308), 0, true, "Translate Words" },
                    { 27, "Management", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9309), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9310), 0, true, "Yönetim" },
                    { 28, "Management", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9310), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9311), 0, true, "Management" },
                    { 29, "AppMenu", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9342), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9343), 0, true, "Uygulama" },
                    { 30, "AppMenu", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9344), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9345), 0, true, "Application" },
                    { 31, "Added", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9346), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9346), 0, true, "Başarıyla Eklendi." },
                    { 32, "Added", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9347), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9347), 0, true, "Successfully Added." },
                    { 33, "Updated", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9348), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9348), 0, true, "Başarıyla Güncellendi." },
                    { 34, "Updated", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9349), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9350), 0, true, "Successfully Updated." },
                    { 35, "Deleted", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9351), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9351), 0, true, "Başarıyla Silindi." },
                    { 36, "Deleted", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9352), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9352), 0, true, "Successfully Deleted." },
                    { 37, "OperationClaimExists", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9353), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9353), 0, true, "Bu operasyon izni zaten mevcut." },
                    { 38, "OperationClaimExists", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9354), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9354), 0, true, "This operation permit already exists." },
                    { 39, "StringLengthMustBeGreaterThanThree", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9355), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9355), 0, true, "Lütfen En Az 3 Karakterden Oluşan Bir İfade Girin." },
                    { 40, "StringLengthMustBeGreaterThanThree", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9356), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9356), 0, true, "Please Enter A Phrase Of At Least 3 Characters." },
                    { 41, "CouldNotBeVerifyCid", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9357), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9357), 0, true, "Kimlik No Doğrulanamadı." },
                    { 42, "CouldNotBeVerifyCid", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9358), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9359), 0, true, "Could not be verify Citizen Id" },
                    { 43, "VerifyCid", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9359), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9360), 0, true, "Kimlik No Doğrulandı." },
                    { 44, "VerifyCid", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9361), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9361), 0, true, "Verify Citizen Id" },
                    { 45, "AuthorizationsDenied", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9362), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9362), 0, true, "Yetkiniz olmayan bir alana girmeye çalıştığınız tespit edildi." },
                    { 46, "AuthorizationsDenied", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9363), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9363), 0, true, "It has been detected that you are trying to enter an area that you do not have authorization." },
                    { 47, "UserNotFound", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9364), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9364), 0, true, "Kimlik Bilgileri Doğrulanamadı. Lütfen Yeni Kayıt Ekranını kullanın." },
                    { 48, "UserNotFound", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9365), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9365), 0, true, "Credentials Could Not Verify. Please use the New Registration Screen." },
                    { 49, "PasswordError", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9366), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9366), 0, true, "Kimlik Bilgileri Doğrulanamadı, Kullanıcı adı ve/veya parola hatalı." },
                    { 50, "PasswordError", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9367), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9368), 0, true, "Credentials Failed to Authenticate, Username and / or password incorrect." },
                    { 51, "SuccessfulLogin", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9368), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9369), 0, true, "Sisteme giriş başarılı." },
                    { 52, "SuccessfulLogin", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9370), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9370), 0, true, "Login to the system is successful." },
                    { 53, "SendMobileCode", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9371), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9371), 0, true, "Lütfen Size SMS Olarak Gönderilen Kodu Girin!" },
                    { 54, "SendMobileCode", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9372), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9372), 0, true, "Please Enter The Code Sent To You By SMS!" },
                    { 55, "NameAlreadyExist", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9373), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9373), 0, true, "Oluşturmaya Çalıştığınız Nesne Zaten Var." },
                    { 56, "NameAlreadyExist", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9374), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9374), 0, true, "The Object You Are Trying To Create Already Exists." },
                    { 57, "WrongCID", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9375), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9375), 0, true, "Vatandaşlık No Sistemimizde Bulunamadı. Lütfen Yeni Kayıt Oluşturun!" },
                    { 58, "WrongCID", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9376), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9377), 0, true, "Citizenship Number Not Found In Our System. Please Create New Registration!" },
                    { 59, "CID", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9377), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9378), 0, true, "Vatandaşlık No" },
                    { 60, "CID", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9379), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9379), 0, true, "Citizenship Number" },
                    { 61, "PasswordEmpty", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9380), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9380), 0, true, "Parola boş olamaz!" },
                    { 62, "PasswordEmpty", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9381), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9381), 0, true, "Password can not be empty!" },
                    { 63, "PasswordLength", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9382), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9382), 0, true, "Minimum 8 Karakter Uzunluğunda Olmalıdır!" },
                    { 64, "PasswordLength", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9383), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9383), 0, true, "Must be at least 8 characters long! " },
                    { 65, "PasswordUppercaseLetter", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9384), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9384), 0, true, "En Az 1 Büyük Harf İçermelidir!" },
                    { 66, "PasswordUppercaseLetter", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9386), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9386), 0, true, "Must Contain At Least 1 Capital Letter!" },
                    { 67, "PasswordLowercaseLetter", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9387), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9387), 0, true, "En Az 1 Küçük Harf İçermelidir!" },
                    { 68, "PasswordLowercaseLetter", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9388), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9388), 0, true, "Must Contain At Least 1 Lowercase Letter!" },
                    { 69, "PasswordDigit", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9389), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9389), 0, true, "En Az 1 Rakam İçermelidir!" },
                    { 70, "PasswordDigit", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9390), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9391), 0, true, "It Must Contain At Least 1 Digit!" },
                    { 71, "PasswordSpecialCharacter", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9391), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9392), 0, true, "En Az 1 Simge İçermelidir!" },
                    { 72, "PasswordSpecialCharacter", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9393), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9393), 0, true, "Must Contain At Least 1 Symbol!" },
                    { 73, "SendPassword", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9394), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9394), 0, true, "Yeni Parolanız E-Posta Adresinize Gönderildi." },
                    { 74, "SendPassword", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9395), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9395), 0, true, "Your new password has been sent to your e-mail address." },
                    { 75, "InvalidCode", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9396), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9396), 0, true, "Geçersiz Bir Kod Girdiniz!" },
                    { 76, "InvalidCode", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9397), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9397), 0, true, "You Entered An Invalid Code!" },
                    { 77, "SmsServiceNotFound", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9398), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9398), 0, true, "SMS Servisine Ulaşılamıyor." },
                    { 78, "SmsServiceNotFound", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9399), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9399), 0, true, "Unable to Reach SMS Service." },
                    { 79, "TrueButCellPhone", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9400), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9401), 0, true, "Bilgiler doğru. Cep telefonu gerekiyor." },
                    { 80, "TrueButCellPhone", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9401), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9402), 0, true, "The information is correct. Cell phone is required." },
                    { 81, "TokenProviderException", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9402), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9403), 0, true, "Token Provider boş olamaz!" },
                    { 82, "TokenProviderException", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9404), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9404), 0, true, "Token Provider cannot be empty!" },
                    { 83, "Unknown", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9405), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9405), 0, true, "Bilinmiyor!" },
                    { 84, "Unknown", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9406), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9406), 0, true, "Unknown!" },
                    { 85, "NewPassword", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9407), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9407), 0, true, "Yeni Parola:" },
                    { 86, "NewPassword", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9408), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9408), 0, true, "New Password:" },
                    { 87, "ChangePassword", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9409), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9409), 0, true, "Parola Değiştir" },
                    { 88, "ChangePassword", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9410), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9410), 0, true, "Change Password" },
                    { 89, "Save", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9411), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9412), 0, true, "Kaydet" },
                    { 90, "Save", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9412), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9413), 0, true, "Save" },
                    { 91, "GroupName", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9413), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9414), 0, true, "Grup Adı" },
                    { 92, "GroupName", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9415), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9415), 0, true, "Group Name" },
                    { 93, "FullName", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9416), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9416), 0, true, "Tam Adı" },
                    { 94, "FullName", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9417), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9417), 0, true, "Full Name" },
                    { 95, "Address", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9418), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9418), 0, true, "Adres" },
                    { 96, "Address", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9419), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9419), 0, true, "Address" },
                    { 97, "Notes", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9420), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9420), 0, true, "Notlar" },
                    { 98, "Notes", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9421), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9421), 0, true, "Notes" },
                    { 99, "ConfirmPassword", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9422), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9423), 0, true, "Parolayı Doğrula" },
                    { 100, "ConfirmPassword", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9423), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9424), 0, true, "Confirm Password" },
                    { 101, "Code", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9424), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9425), 0, true, "Kod" },
                    { 102, "Code", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9426), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9426), 0, true, "Code" },
                    { 103, "Alias", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9427), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9427), 0, true, "Görünen Ad" },
                    { 104, "Alias", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9428), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9428), 0, true, "Alias" },
                    { 105, "Description", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9429), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9429), 0, true, "Açıklama" },
                    { 106, "Description", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9430), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9430), 0, true, "Description" },
                    { 107, "Value", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9431), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9431), 0, true, "Değer" },
                    { 108, "Value", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9432), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9432), 0, true, "Value" },
                    { 109, "LangCode", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9433), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9433), 0, true, "Dil Kodu" },
                    { 110, "LangCode", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9434), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9435), 0, true, "Lang Code" },
                    { 111, "Name", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9435), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9436), 0, true, "Adı" },
                    { 112, "Name", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9436), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9437), 0, true, "Name" },
                    { 113, "MobilePhones", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9438), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9438), 0, true, "Cep Telefonu" },
                    { 114, "MobilePhones", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9440), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9440), 0, true, "Mobile Phone" },
                    { 115, "NoRecordsFound", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9441), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9441), 0, true, "Kayıt Bulunamadı" },
                    { 116, "NoRecordsFound", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9442), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9442), 0, true, "No Records Found" },
                    { 117, "Required", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9443), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9444), 0, true, "Bu alan zorunludur!" },
                    { 118, "Required", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9444), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9445), 0, true, "This field is required!" },
                    { 119, "Permissions", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9445), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9446), 0, true, "Permissions" },
                    { 120, "Permissions", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9447), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9447), 0, true, "İzinler" },
                    { 121, "GroupList", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9474), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9475), 0, true, "Grup Listesi" },
                    { 122, "GroupList", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9476), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9476), 0, true, "Group List" },
                    { 123, "GrupPermissions", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9477), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9477), 0, true, "Grup Yetkileri" },
                    { 124, "GrupPermissions", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9478), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9479), 0, true, "Grup Permissions" },
                    { 125, "Add", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9479), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9480), 0, true, "Ekle" },
                    { 126, "Add", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9480), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9481), 0, true, "Add" },
                    { 127, "UserList", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9482), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9482), 0, true, "Kullanıcı Listesi" },
                    { 128, "UserList", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9483), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9483), 0, true, "User List" },
                    { 129, "OperationClaimList", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9484), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9484), 0, true, "Yetki Listesi" },
                    { 130, "OperationClaimList", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9486), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9486), 0, true, "OperationClaim List" },
                    { 131, "LanguageList", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9487), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9487), 0, true, "Dil Listesi" },
                    { 132, "LanguageList", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9488), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9488), 0, true, "Language List" },
                    { 133, "TranslateList", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9489), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9489), 0, true, "Dil Çeviri Listesi" },
                    { 134, "TranslateList", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9490), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9490), 0, true, "Translate List" },
                    { 135, "LogList", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9491), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9491), 0, true, "İşlem Kütüğü" },
                    { 136, "LogList", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9492), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9493), 0, true, "LogList" },
                    { 137, "DeleteConfirm", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9493), 0, false, 1, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9494), 0, true, "Emin misiniz?" },
                    { 138, "DeleteConfirm", new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9495), 0, false, 2, new DateTime(2026, 12, 23, 12, 29, 20, 89, DateTimeKind.Local).AddTicks(9495), 0, true, "Are you sure?" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_MobileLogins_ExternalUserId_Provider",
                table: "MobileLogins",
                columns: new[] { "ExternalUserId", "Provider" });

            migrationBuilder.CreateIndex(
                name: "IX_Users_CitizenId",
                table: "Users",
                column: "CitizenId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_MobilePhones",
                table: "Users",
                column: "MobilePhones");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GroupClaims");

            migrationBuilder.DropTable(
                name: "Groups");

            migrationBuilder.DropTable(
                name: "Languages");

            migrationBuilder.DropTable(
                name: "Logs");

            migrationBuilder.DropTable(
                name: "MobileLogins");

            migrationBuilder.DropTable(
                name: "OperationClaims");

            migrationBuilder.DropTable(
                name: "Translates");

            migrationBuilder.DropTable(
                name: "UserClaims");

            migrationBuilder.DropTable(
                name: "UserGroups");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
