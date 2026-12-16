using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PharmaLink.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixedBranchNullOnUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Batches_Branches_BranchId",
                table: "Batches");

            migrationBuilder.DropForeignKey(
                name: "FK_Batches_Drugs_DrugId",
                table: "Batches");

            migrationBuilder.AddForeignKey(
                name: "FK_Batches_Branches_BranchId",
                table: "Batches",
                column: "BranchId",
                principalTable: "Branches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Batches_Drugs_DrugId",
                table: "Batches",
                column: "DrugId",
                principalTable: "Drugs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Batches_Branches_BranchId",
                table: "Batches");

            migrationBuilder.DropForeignKey(
                name: "FK_Batches_Drugs_DrugId",
                table: "Batches");

            migrationBuilder.AddForeignKey(
                name: "FK_Batches_Branches_BranchId",
                table: "Batches",
                column: "BranchId",
                principalTable: "Branches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Batches_Drugs_DrugId",
                table: "Batches",
                column: "DrugId",
                principalTable: "Drugs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
