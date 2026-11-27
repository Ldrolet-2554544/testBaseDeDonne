using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Demo.Data.Migrations
{
    /// <inheritdoc />
    public partial class SuppClientSetNull : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Gateaux_Clients_ClientId",
                table: "Gateaux");

            migrationBuilder.AddForeignKey(
                name: "FK_Gateaux_Clients_ClientId",
                table: "Gateaux",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Gateaux_Clients_ClientId",
                table: "Gateaux");

            migrationBuilder.AddForeignKey(
                name: "FK_Gateaux_Clients_ClientId",
                table: "Gateaux",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id");
        }
    }
}
