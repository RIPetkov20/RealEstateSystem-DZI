using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RealEstateSystem.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddNewFieldsForParties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsLegalEntity",
                table: "LandlordOrSellers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "RepresentativeOfficeName",
                table: "LandlordOrSellers",
                type: "nvarchar(MAX)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UIC",
                table: "LandlordOrSellers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsLegalEntity",
                table: "Clients",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "RepresentativeOfficeName",
                table: "Clients",
                type: "nvarchar(MAX)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UIC",
                table: "Clients",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsLegalEntity",
                table: "LandlordOrSellers");

            migrationBuilder.DropColumn(
                name: "RepresentativeOfficeName",
                table: "LandlordOrSellers");

            migrationBuilder.DropColumn(
                name: "UIC",
                table: "LandlordOrSellers");

            migrationBuilder.DropColumn(
                name: "IsLegalEntity",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "RepresentativeOfficeName",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "UIC",
                table: "Clients");
        }
    }
}
