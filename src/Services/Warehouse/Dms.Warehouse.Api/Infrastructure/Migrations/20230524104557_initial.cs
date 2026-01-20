using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dms.Warehouse.Api.Infrastructure.Migrations
{
    public partial class initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MeasurementUnits",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ShortName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    Multiplier = table.Column<double>(type: "double precision", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    NameUz = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    NameRu = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    NameKa = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeasurementUnits", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductOutcomes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductOutcomes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductProviders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    Code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Details = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductProviders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Skues",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    Price = table.Column<double>(type: "double precision", nullable: false),
                    Amount = table.Column<double>(type: "double precision", nullable: false),
                    MeasurementUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    Number = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skues", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MeasurementUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    Barcode = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    NameUz = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    NameRu = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    NameKa = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_MeasurementUnits_MeasurementUnitId",
                        column: x => x.MeasurementUnitId,
                        principalTable: "MeasurementUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductIncomes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    ProductProviderId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductIncomes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductIncomes_ProductProviders_ProductProviderId",
                        column: x => x.ProductProviderId,
                        principalTable: "ProductProviders",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ProductOutcomeItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SkuId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductOutcomeId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductProviderId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductOutcomeItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductOutcomeItems_ProductOutcomes_ProductOutcomeId",
                        column: x => x.ProductOutcomeId,
                        principalTable: "ProductOutcomes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductOutcomeItems_ProductProviders_ProductProviderId",
                        column: x => x.ProductProviderId,
                        principalTable: "ProductProviders",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ProductOutcomeItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductIncomeItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SkuId = table.Column<Guid>(type: "uuid", nullable: false),
                    Markup = table.Column<double>(type: "double precision", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductIncomeId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductProviderId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductIncomeItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductIncomeItems_ProductIncomes_ProductIncomeId",
                        column: x => x.ProductIncomeId,
                        principalTable: "ProductIncomes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductIncomeItems_ProductProviders_ProductProviderId",
                        column: x => x.ProductProviderId,
                        principalTable: "ProductProviders",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ProductIncomeItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MeasurementUnits_Id",
                table: "MeasurementUnits",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_MeasurementUnits_Name",
                table: "MeasurementUnits",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_ProductIncomeItems_Id",
                table: "ProductIncomeItems",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_ProductIncomeItems_ProductId",
                table: "ProductIncomeItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductIncomeItems_ProductIncomeId",
                table: "ProductIncomeItems",
                column: "ProductIncomeId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductIncomeItems_ProductProviderId",
                table: "ProductIncomeItems",
                column: "ProductProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductIncomes_Id",
                table: "ProductIncomes",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_ProductIncomes_ProductProviderId",
                table: "ProductIncomes",
                column: "ProductProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductOutcomeItems_Id",
                table: "ProductOutcomeItems",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_ProductOutcomeItems_ProductId",
                table: "ProductOutcomeItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductOutcomeItems_ProductOutcomeId",
                table: "ProductOutcomeItems",
                column: "ProductOutcomeId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductOutcomeItems_ProductProviderId",
                table: "ProductOutcomeItems",
                column: "ProductProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductOutcomes_Id",
                table: "ProductOutcomes",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_ProductProviders_Id",
                table: "ProductProviders",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Barcode",
                table: "Products",
                column: "Barcode");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Id",
                table: "Products",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Products_MeasurementUnitId",
                table: "Products",
                column: "MeasurementUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Name",
                table: "Products",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Skues_Number",
                table: "Skues",
                column: "Number");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductIncomeItems");

            migrationBuilder.DropTable(
                name: "ProductOutcomeItems");

            migrationBuilder.DropTable(
                name: "Skues");

            migrationBuilder.DropTable(
                name: "ProductIncomes");

            migrationBuilder.DropTable(
                name: "ProductOutcomes");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "ProductProviders");

            migrationBuilder.DropTable(
                name: "MeasurementUnits");
        }
    }
}
