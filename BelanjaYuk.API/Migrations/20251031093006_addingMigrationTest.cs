using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BelanjaYuk.API.Migrations
{
    /// <inheritdoc />
    public partial class addingMigrationTest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LtCategory",
                columns: table => new
                {
                    IdCategory = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DateIn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateUp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserIn = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    UserUp = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LtCategory", x => x.IdCategory);
                });

            migrationBuilder.CreateTable(
                name: "LtGender",
                columns: table => new
                {
                    IdGender = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    GenderName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DateIn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserIn = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    DateUp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserUp = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LtGender", x => x.IdGender);
                });

            migrationBuilder.CreateTable(
                name: "LtPayment",
                columns: table => new
                {
                    IdPayment = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    PaymentName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DateIn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateUp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserIn = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    UserUp = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LtPayment", x => x.IdPayment);
                });

            migrationBuilder.CreateTable(
                name: "MsUser",
                columns: table => new
                {
                    IdUser = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DOB = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateIn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserIn = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    DateUp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserUp = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    IdGender = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MsUser", x => x.IdUser);
                    table.ForeignKey(
                        name: "FK_MsUser_LtGender",
                        column: x => x.IdGender,
                        principalTable: "LtGender",
                        principalColumn: "IdGender");
                });

            migrationBuilder.CreateTable(
                name: "MsUserPassword",
                columns: table => new
                {
                    IdUserPassword = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    IdUser = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    PasswordHashed = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DateIn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateUp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserIn = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    UserUp = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MsUserPassword", x => x.IdUserPassword);
                    table.ForeignKey(
                        name: "FK_MsUserPassword_MsUser",
                        column: x => x.IdUser,
                        principalTable: "MsUser",
                        principalColumn: "IdUser");
                });

            migrationBuilder.CreateTable(
                name: "MsUserSeller",
                columns: table => new
                {
                    IdUserSeller = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    IdUser = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    StoreName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SellerDesc = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DateIn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateUp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserIn = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    UserUp = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MsUserSeller", x => x.IdUserSeller);
                    table.ForeignKey(
                        name: "FK_MsUserSeller_MsUser",
                        column: x => x.IdUser,
                        principalTable: "MsUser",
                        principalColumn: "IdUser");
                });

            migrationBuilder.CreateTable(
                name: "TrBuyerTransaction",
                columns: table => new
                {
                    IdBuyerTransaction = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    IdUser = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    IdPayment = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    FinalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Rating = table.Column<int>(type: "int", nullable: true),
                    RatingComment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DateIn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateUp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserIn = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    UserUp = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrBuyerTransaction", x => x.IdBuyerTransaction);
                    table.ForeignKey(
                        name: "FK_TrBuyerTransaction_LtPayment",
                        column: x => x.IdPayment,
                        principalTable: "LtPayment",
                        principalColumn: "IdPayment");
                    table.ForeignKey(
                        name: "FK_TrBuyerTransaction_MsUser",
                        column: x => x.IdUser,
                        principalTable: "MsUser",
                        principalColumn: "IdUser");
                });

            migrationBuilder.CreateTable(
                name: "TrHomeAddress",
                columns: table => new
                {
                    IdHomeAddress = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    IdUser = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    Provinsi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    KotaKabupaten = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Kecamatan = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    KodePos = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    HomeAddressDesc = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IsPrimaryAddress = table.Column<bool>(type: "bit", nullable: true),
                    DateIn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateUp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserIn = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    UserUp = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrHomeAddress", x => x.IdHomeAddress);
                    table.ForeignKey(
                        name: "FK_TrHomeAddress_MsUser",
                        column: x => x.IdUser,
                        principalTable: "MsUser",
                        principalColumn: "IdUser");
                });

            migrationBuilder.CreateTable(
                name: "MsProduct",
                columns: table => new
                {
                    IdProduct = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    IdUserSeller = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    ProductName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ProductDesc = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Discount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IdCategory = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    DateIn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateUp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserIn = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    UserUp = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MsProduct", x => x.IdProduct);
                    table.ForeignKey(
                        name: "FK_MsProduct_LtCategory",
                        column: x => x.IdCategory,
                        principalTable: "LtCategory",
                        principalColumn: "IdCategory");
                    table.ForeignKey(
                        name: "FK_MsProduct_MsUserSeller",
                        column: x => x.IdUserSeller,
                        principalTable: "MsUserSeller",
                        principalColumn: "IdUserSeller");
                });

            migrationBuilder.CreateTable(
                name: "TrBuyerCart",
                columns: table => new
                {
                    IdBuyerCart = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    IdUser = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    IdProduct = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    Qty = table.Column<int>(type: "int", nullable: true),
                    DateIn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateUp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserIn = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    UserUp = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrBuyerCart", x => x.IdBuyerCart);
                    table.ForeignKey(
                        name: "FK_TrBuyerCart_MsProduct",
                        column: x => x.IdProduct,
                        principalTable: "MsProduct",
                        principalColumn: "IdProduct");
                    table.ForeignKey(
                        name: "FK_TrBuyerCart_MsUser",
                        column: x => x.IdUser,
                        principalTable: "MsUser",
                        principalColumn: "IdUser");
                });

            migrationBuilder.CreateTable(
                name: "TrBuyerTransactionDetail",
                columns: table => new
                {
                    IdBuyerTransactionDetail = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    IdBuyerTransaction = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    IdProduct = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    Qty = table.Column<int>(type: "int", nullable: true),
                    PriceOfProduct = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DiscountProduct = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Rating = table.Column<int>(type: "int", nullable: true),
                    RatingComment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    UserIn = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    UserUp = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    DateIn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateUp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrBuyerTransactionDetail", x => x.IdBuyerTransactionDetail);
                    table.ForeignKey(
                        name: "FK_TrBTD_MsProduct",
                        column: x => x.IdProduct,
                        principalTable: "MsProduct",
                        principalColumn: "IdProduct");
                    table.ForeignKey(
                        name: "FK_TrBTD_TrBuyerTransaction",
                        column: x => x.IdBuyerTransaction,
                        principalTable: "TrBuyerTransaction",
                        principalColumn: "IdBuyerTransaction");
                });

            migrationBuilder.CreateTable(
                name: "TrProductImages",
                columns: table => new
                {
                    IdProductImages = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    IdProduct = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    ProductImage = table.Column<string>(type: "nvarchar(MAX)", nullable: true),
                    DateIn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateUp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserIn = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    UserUp = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrProductImages", x => x.IdProductImages);
                    table.ForeignKey(
                        name: "FK_TrProductImages_MsProduct",
                        column: x => x.IdProduct,
                        principalTable: "MsProduct",
                        principalColumn: "IdProduct");
                });

            migrationBuilder.CreateIndex(
                name: "IX_MsProduct_IdCategory",
                table: "MsProduct",
                column: "IdCategory");

            migrationBuilder.CreateIndex(
                name: "IX_MsProduct_IdUserSeller",
                table: "MsProduct",
                column: "IdUserSeller");

            migrationBuilder.CreateIndex(
                name: "IX_MsUser_IdGender",
                table: "MsUser",
                column: "IdGender");

            migrationBuilder.CreateIndex(
                name: "IX_MsUserPassword_IdUser",
                table: "MsUserPassword",
                column: "IdUser",
                unique: true,
                filter: "[IdUser] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_MsUserSeller_IdUser",
                table: "MsUserSeller",
                column: "IdUser",
                unique: true,
                filter: "[IdUser] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_TrBuyerCart_IdProduct",
                table: "TrBuyerCart",
                column: "IdProduct");

            migrationBuilder.CreateIndex(
                name: "IX_TrBuyerCart_IdUser",
                table: "TrBuyerCart",
                column: "IdUser");

            migrationBuilder.CreateIndex(
                name: "IX_TrBuyerTransaction_IdPayment",
                table: "TrBuyerTransaction",
                column: "IdPayment");

            migrationBuilder.CreateIndex(
                name: "IX_TrBuyerTransaction_IdUser",
                table: "TrBuyerTransaction",
                column: "IdUser");

            migrationBuilder.CreateIndex(
                name: "IX_TrBTD_IdBuyerTransaction",
                table: "TrBuyerTransactionDetail",
                column: "IdBuyerTransaction");

            migrationBuilder.CreateIndex(
                name: "IX_TrBTD_IdProduct",
                table: "TrBuyerTransactionDetail",
                column: "IdProduct");

            migrationBuilder.CreateIndex(
                name: "IX_TrHomeAddress_IdUser",
                table: "TrHomeAddress",
                column: "IdUser");

            migrationBuilder.CreateIndex(
                name: "IX_TrProductImages_IdProduct",
                table: "TrProductImages",
                column: "IdProduct");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MsUserPassword");

            migrationBuilder.DropTable(
                name: "TrBuyerCart");

            migrationBuilder.DropTable(
                name: "TrBuyerTransactionDetail");

            migrationBuilder.DropTable(
                name: "TrHomeAddress");

            migrationBuilder.DropTable(
                name: "TrProductImages");

            migrationBuilder.DropTable(
                name: "TrBuyerTransaction");

            migrationBuilder.DropTable(
                name: "MsProduct");

            migrationBuilder.DropTable(
                name: "LtPayment");

            migrationBuilder.DropTable(
                name: "LtCategory");

            migrationBuilder.DropTable(
                name: "MsUserSeller");

            migrationBuilder.DropTable(
                name: "MsUser");

            migrationBuilder.DropTable(
                name: "LtGender");
        }
    }
}
