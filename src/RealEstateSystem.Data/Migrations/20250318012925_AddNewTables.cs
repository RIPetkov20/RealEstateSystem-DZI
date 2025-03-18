using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RealEstateSystem.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddNewTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AfterRepair",
                table: "Properties",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ConstructionTypeId",
                table: "Properties",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DegreeOfCompletionId",
                table: "Properties",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FloorId",
                table: "Properties",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FloorNumber",
                table: "Properties",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ForRepair",
                table: "Properties",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Furnished",
                table: "Properties",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "GarageOrParkingSpace",
                table: "Properties",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Gasified",
                table: "Properties",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "InAClosedComplex",
                table: "Properties",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "MountainPanorama",
                table: "Properties",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SeaPanorama",
                table: "Properties",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "Space",
                table: "Properties",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Unfurnished",
                table: "Properties",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "Yard",
                table: "Properties",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "YearOfConstruction",
                table: "Properties",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ConstructionTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConstructionTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DegreesOfCompletion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DegreesOfCompletion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Floors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Floors", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Properties_ConstructionTypeId",
                table: "Properties",
                column: "ConstructionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Properties_DegreeOfCompletionId",
                table: "Properties",
                column: "DegreeOfCompletionId");

            migrationBuilder.CreateIndex(
                name: "IX_Properties_FloorId",
                table: "Properties",
                column: "FloorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Properties_ConstructionTypes_ConstructionTypeId",
                table: "Properties",
                column: "ConstructionTypeId",
                principalTable: "ConstructionTypes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Properties_DegreesOfCompletion_DegreeOfCompletionId",
                table: "Properties",
                column: "DegreeOfCompletionId",
                principalTable: "DegreesOfCompletion",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Properties_Floors_FloorId",
                table: "Properties",
                column: "FloorId",
                principalTable: "Floors",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Properties_ConstructionTypes_ConstructionTypeId",
                table: "Properties");

            migrationBuilder.DropForeignKey(
                name: "FK_Properties_DegreesOfCompletion_DegreeOfCompletionId",
                table: "Properties");

            migrationBuilder.DropForeignKey(
                name: "FK_Properties_Floors_FloorId",
                table: "Properties");

            migrationBuilder.DropTable(
                name: "ConstructionTypes");

            migrationBuilder.DropTable(
                name: "DegreesOfCompletion");

            migrationBuilder.DropTable(
                name: "Floors");

            migrationBuilder.DropIndex(
                name: "IX_Properties_ConstructionTypeId",
                table: "Properties");

            migrationBuilder.DropIndex(
                name: "IX_Properties_DegreeOfCompletionId",
                table: "Properties");

            migrationBuilder.DropIndex(
                name: "IX_Properties_FloorId",
                table: "Properties");

            migrationBuilder.DropColumn(
                name: "AfterRepair",
                table: "Properties");

            migrationBuilder.DropColumn(
                name: "ConstructionTypeId",
                table: "Properties");

            migrationBuilder.DropColumn(
                name: "DegreeOfCompletionId",
                table: "Properties");

            migrationBuilder.DropColumn(
                name: "FloorId",
                table: "Properties");

            migrationBuilder.DropColumn(
                name: "FloorNumber",
                table: "Properties");

            migrationBuilder.DropColumn(
                name: "ForRepair",
                table: "Properties");

            migrationBuilder.DropColumn(
                name: "Furnished",
                table: "Properties");

            migrationBuilder.DropColumn(
                name: "GarageOrParkingSpace",
                table: "Properties");

            migrationBuilder.DropColumn(
                name: "Gasified",
                table: "Properties");

            migrationBuilder.DropColumn(
                name: "InAClosedComplex",
                table: "Properties");

            migrationBuilder.DropColumn(
                name: "MountainPanorama",
                table: "Properties");

            migrationBuilder.DropColumn(
                name: "SeaPanorama",
                table: "Properties");

            migrationBuilder.DropColumn(
                name: "Space",
                table: "Properties");

            migrationBuilder.DropColumn(
                name: "Unfurnished",
                table: "Properties");

            migrationBuilder.DropColumn(
                name: "Yard",
                table: "Properties");

            migrationBuilder.DropColumn(
                name: "YearOfConstruction",
                table: "Properties");
        }
    }
}
