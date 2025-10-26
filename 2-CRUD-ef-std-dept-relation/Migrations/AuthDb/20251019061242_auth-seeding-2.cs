using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace _2_CRUD_ef_std_dept_relation.Migrations.AuthDb
{
    /// <inheritdoc />
    public partial class authseeding2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "00000-00-0000002");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "00000-00-0000003");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "00000-00-0000001", "00000-00-0000004" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "00000-00-0000001");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "00000-00-0000004");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "1d82ad25-dace-4cfc-8094-897d9b95f246", null, "student", "STUDENT" },
                    { "9a9680ec-39da-47b6-8cbd-b10f63da19f6", null, "Instrutor", "INSTRUCTOR" },
                    { "9f0926d0-954c-4d55-81f6-7e4c0b3448ff", null, "Admin", "ADMIN" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "77600d6a-4908-4785-bda0-72ca7cc3756f", 0, "1e9a22a5-e9db-42ab-bf87-84abc27bc667", "admin@iti.gov", false, false, null, null, null, "AQAAAAIAAYagAAAAEOBQf4ExBJ4VH2UFByOY0jHqx2NKO4cfYbJlURb4wS+A+SNfhejg/sHK4OKyZZnHdw==", null, false, "a645be70-7c52-4d7a-b471-154451c6b1f9", false, "admin@iti.gov" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "9f0926d0-954c-4d55-81f6-7e4c0b3448ff", "77600d6a-4908-4785-bda0-72ca7cc3756f" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1d82ad25-dace-4cfc-8094-897d9b95f246");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "9a9680ec-39da-47b6-8cbd-b10f63da19f6");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "9f0926d0-954c-4d55-81f6-7e4c0b3448ff", "77600d6a-4908-4785-bda0-72ca7cc3756f" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "9f0926d0-954c-4d55-81f6-7e4c0b3448ff");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "77600d6a-4908-4785-bda0-72ca7cc3756f");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "00000-00-0000001", null, "Admin", "ADMIN" },
                    { "00000-00-0000002", null, "student", "STUDENT" },
                    { "00000-00-0000003", null, "Instrutor", "INSTRUCTOR" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "00000-00-0000004", 0, "ed8d2a6d-e510-4d34-b4cc-3bdb81a9e6aa", "admin@iti.gov", false, false, null, null, null, "AQAAAAIAAYagAAAAEGzwfmrYueyUrvGkeUuMKro8DqXTiHTkeHdtxB86BmYFCTDtwJ/3N+JYK3wuZJTuMg==", null, false, "155ed2a4-9674-4b7d-b2b3-8c6361a0ef3c", false, "admin@iti.gov" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "00000-00-0000001", "00000-00-0000004" });
        }
    }
}
