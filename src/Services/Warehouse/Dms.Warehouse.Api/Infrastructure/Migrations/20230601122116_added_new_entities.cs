using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dms.Warehouse.Api.Infrastructure.Migrations
{
    public partial class added_new_entities : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductIncomeItems_ProductIncomes_ProductIncomeId",
                table: "ProductIncomeItems");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductIncomeItems_Products_ProductId",
                table: "ProductIncomeItems");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductOutcomeItems_ProductOutcomes_ProductOutcomeId",
                table: "ProductOutcomeItems");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductOutcomeItems_Products_ProductId",
                table: "ProductOutcomeItems");

            migrationBuilder.DropIndex(
                name: "IX_ProductOutcomeItems_ProductId",
                table: "ProductOutcomeItems");

            migrationBuilder.DropIndex(
                name: "IX_ProductIncomeItems_ProductId",
                table: "ProductIncomeItems");

            migrationBuilder.DropColumn(
                name: "ProductId",
                table: "ProductOutcomeItems");

            migrationBuilder.DropColumn(
                name: "ProductId",
                table: "ProductIncomeItems");

            migrationBuilder.RenameColumn(
                name: "ProductOutcomeId",
                table: "ProductOutcomeItems",
                newName: "OutcomeId");

            migrationBuilder.RenameIndex(
                name: "IX_ProductOutcomeItems_ProductOutcomeId",
                table: "ProductOutcomeItems",
                newName: "IX_ProductOutcomeItems_OutcomeId");

            migrationBuilder.RenameColumn(
                name: "ProductIncomeId",
                table: "ProductIncomeItems",
                newName: "IncomeId");

            migrationBuilder.RenameIndex(
                name: "IX_ProductIncomeItems_ProductIncomeId",
                table: "ProductIncomeItems",
                newName: "IX_ProductIncomeItems_IncomeId");

            migrationBuilder.AddColumn<Guid>(
                name: "WarehouseId",
                table: "ProductOutcomes",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "WarehouseId",
                table: "ProductIncomes",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "Warehouses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    NameUz = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    NameRu = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    NameKa = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Warehouses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WarehouseSkues",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CurrentStock = table.Column<double>(type: "double precision", nullable: false),
                    WarehouseId = table.Column<Guid>(type: "uuid", nullable: false),
                    SkuId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WarehouseSkues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WarehouseSkues_Skues_SkuId",
                        column: x => x.SkuId,
                        principalTable: "Skues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WarehouseSkues_Warehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Skues_MeasurementUnitId",
                table: "Skues",
                column: "MeasurementUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductOutcomes_WarehouseId",
                table: "ProductOutcomes",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductOutcomeItems_SkuId",
                table: "ProductOutcomeItems",
                column: "SkuId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductIncomes_WarehouseId",
                table: "ProductIncomes",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductIncomeItems_SkuId",
                table: "ProductIncomeItems",
                column: "SkuId");

            migrationBuilder.CreateIndex(
                name: "IX_Warehouses_Code",
                table: "Warehouses",
                column: "Code");

            migrationBuilder.CreateIndex(
                name: "IX_Warehouses_Id",
                table: "Warehouses",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseSkues_Id",
                table: "WarehouseSkues",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseSkues_SkuId",
                table: "WarehouseSkues",
                column: "SkuId");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseSkues_WarehouseId",
                table: "WarehouseSkues",
                column: "WarehouseId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductIncomeItems_ProductIncomes_IncomeId",
                table: "ProductIncomeItems",
                column: "IncomeId",
                principalTable: "ProductIncomes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductIncomeItems_Skues_SkuId",
                table: "ProductIncomeItems",
                column: "SkuId",
                principalTable: "Skues",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductIncomes_Warehouses_WarehouseId",
                table: "ProductIncomes",
                column: "WarehouseId",
                principalTable: "Warehouses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductOutcomeItems_ProductOutcomes_OutcomeId",
                table: "ProductOutcomeItems",
                column: "OutcomeId",
                principalTable: "ProductOutcomes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductOutcomeItems_Skues_SkuId",
                table: "ProductOutcomeItems",
                column: "SkuId",
                principalTable: "Skues",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductOutcomes_Warehouses_WarehouseId",
                table: "ProductOutcomes",
                column: "WarehouseId",
                principalTable: "Warehouses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Skues_MeasurementUnits_MeasurementUnitId",
                table: "Skues",
                column: "MeasurementUnitId",
                principalTable: "MeasurementUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductIncomeItems_ProductIncomes_IncomeId",
                table: "ProductIncomeItems");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductIncomeItems_Skues_SkuId",
                table: "ProductIncomeItems");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductIncomes_Warehouses_WarehouseId",
                table: "ProductIncomes");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductOutcomeItems_ProductOutcomes_OutcomeId",
                table: "ProductOutcomeItems");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductOutcomeItems_Skues_SkuId",
                table: "ProductOutcomeItems");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductOutcomes_Warehouses_WarehouseId",
                table: "ProductOutcomes");

            migrationBuilder.DropForeignKey(
                name: "FK_Skues_MeasurementUnits_MeasurementUnitId",
                table: "Skues");

            migrationBuilder.DropTable(
                name: "WarehouseSkues");

            migrationBuilder.DropTable(
                name: "Warehouses");

            migrationBuilder.DropIndex(
                name: "IX_Skues_MeasurementUnitId",
                table: "Skues");

            migrationBuilder.DropIndex(
                name: "IX_ProductOutcomes_WarehouseId",
                table: "ProductOutcomes");

            migrationBuilder.DropIndex(
                name: "IX_ProductOutcomeItems_SkuId",
                table: "ProductOutcomeItems");

            migrationBuilder.DropIndex(
                name: "IX_ProductIncomes_WarehouseId",
                table: "ProductIncomes");

            migrationBuilder.DropIndex(
                name: "IX_ProductIncomeItems_SkuId",
                table: "ProductIncomeItems");

            migrationBuilder.DropColumn(
                name: "WarehouseId",
                table: "ProductOutcomes");

            migrationBuilder.DropColumn(
                name: "WarehouseId",
                table: "ProductIncomes");

            migrationBuilder.RenameColumn(
                name: "OutcomeId",
                table: "ProductOutcomeItems",
                newName: "ProductOutcomeId");

            migrationBuilder.RenameIndex(
                name: "IX_ProductOutcomeItems_OutcomeId",
                table: "ProductOutcomeItems",
                newName: "IX_ProductOutcomeItems_ProductOutcomeId");

            migrationBuilder.RenameColumn(
                name: "IncomeId",
                table: "ProductIncomeItems",
                newName: "ProductIncomeId");

            migrationBuilder.RenameIndex(
                name: "IX_ProductIncomeItems_IncomeId",
                table: "ProductIncomeItems",
                newName: "IX_ProductIncomeItems_ProductIncomeId");

            migrationBuilder.AddColumn<Guid>(
                name: "ProductId",
                table: "ProductOutcomeItems",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ProductId",
                table: "ProductIncomeItems",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_ProductOutcomeItems_ProductId",
                table: "ProductOutcomeItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductIncomeItems_ProductId",
                table: "ProductIncomeItems",
                column: "ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductIncomeItems_ProductIncomes_ProductIncomeId",
                table: "ProductIncomeItems",
                column: "ProductIncomeId",
                principalTable: "ProductIncomes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductIncomeItems_Products_ProductId",
                table: "ProductIncomeItems",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductOutcomeItems_ProductOutcomes_ProductOutcomeId",
                table: "ProductOutcomeItems",
                column: "ProductOutcomeId",
                principalTable: "ProductOutcomes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductOutcomeItems_Products_ProductId",
                table: "ProductOutcomeItems",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
