using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RealEstateSystem.Data.Migrations
{
    /// <inheritdoc />
    public partial class ChangeValueOfInquiryStatusRecord : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "InquiryStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Установена връзка с клиента");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "InquiryStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Установена връзка с потребителя");
        }
    }
}
