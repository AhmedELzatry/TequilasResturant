using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TequliasRestaurant.Migrations
{
    /// <inheritdoc />
    public partial class SeedUserRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7babfdf1-620f-465e-8c8e-5099819cecd7");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7ce795af-84ed-4501-92f4-5b6694892788");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "be0937b9-debd-4c2b-8411-07242e5a04e7");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "30249d2b-f7a9-467a-8611-dc1c95fc9c06", "b1836c68-b94a-4eff-8213-7d5abd67a83b", "Owner", "owner" },
                    { "437ad812-fe46-4ef8-bfbe-6e7e7259b583", "a5ab1614-2a7a-4d32-8e1b-4d91e25cf194", "Customer", "customer" },
                    { "fe909b5d-1823-4b89-b2b9-68f1ad3a2cfc", "26c837e7-ca89-4073-8c08-603eb754571f", "Admin", "admin" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { "437ad812-fe46-4ef8-bfbe-6e7e7259b583", "3e454d02-2fb2-47ae-a90c-59b3016e5855" },
                    { "30249d2b-f7a9-467a-8611-dc1c95fc9c06", "aaa0deff-979f-4036-ad1a-ed81b8f6fd4e" },
                    { "fe909b5d-1823-4b89-b2b9-68f1ad3a2cfc", "f9bfd2be-a771-431b-8488-b00c1896a6a9" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "437ad812-fe46-4ef8-bfbe-6e7e7259b583", "3e454d02-2fb2-47ae-a90c-59b3016e5855" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "30249d2b-f7a9-467a-8611-dc1c95fc9c06", "aaa0deff-979f-4036-ad1a-ed81b8f6fd4e" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "fe909b5d-1823-4b89-b2b9-68f1ad3a2cfc", "f9bfd2be-a771-431b-8488-b00c1896a6a9" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "30249d2b-f7a9-467a-8611-dc1c95fc9c06");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "437ad812-fe46-4ef8-bfbe-6e7e7259b583");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "fe909b5d-1823-4b89-b2b9-68f1ad3a2cfc");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "7babfdf1-620f-465e-8c8e-5099819cecd7", "03af726e-a762-4e4e-9ad1-e154cdf3b374", "Owner", "owner" },
                    { "7ce795af-84ed-4501-92f4-5b6694892788", "93858b3c-cae2-4034-bf25-9463aa3fd799", "Customer", "customer" },
                    { "be0937b9-debd-4c2b-8411-07242e5a04e7", "af105dac-f80d-4dcf-b99e-cdbf1f36a7ef", "Admin", "admin" }
                });
        }
    }
}
