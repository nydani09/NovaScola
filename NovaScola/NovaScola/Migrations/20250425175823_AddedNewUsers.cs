using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NovaScola.Migrations
{
    /// <inheritdoc />
    public partial class AddedNewUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "id",
                keyValue: 1,
                column: "name",
                value: "Nyikos Daniel");

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "id", "Identity", "email", "name", "password" },
                values: new object[,]
                {
                    { 3, 2, "johndoe@gmail.com", "John Doe", "johndoe" },
                    { 4, 1, "tomika2001@gmail.com", "Szabó Tamás", "tamas1234" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "id",
                keyValue: 1,
                column: "name",
                value: "Daniel");
        }
    }
}
