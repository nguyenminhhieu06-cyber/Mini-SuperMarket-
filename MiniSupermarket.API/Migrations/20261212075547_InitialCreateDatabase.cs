using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Rau củ hữu cơ", "Rau cải xanh, cà rốt Đà Lạt, bông cải xanh, cà chua bi trồng hữu cơ" },
                    { 2, "Trái cây tươi & nhập khẩu", "Táo Envy, nho không hạt, bơ sáp, kiwi vàng, chuối laba" },
                    { 3, "Thịt sạch & Gia cầm", "Ức gà phi lê, thịt heo nạc thăn, thịt bò Úc, đùi gà ta" },
                    { 4, "Cá & Hải sản tươi", "Cá hồi Na Uy, tôm sú, cá basa phi lê, mực ống tươi" },
                    { 5, "Trứng & Sữa tươi", "Trứng gà omega-3, sữa tươi nguyên kem, sữa chua Hy Lạp không đường" },
                    { 6, "Gạo & Ngũ cốc nguyên hạt", "Gạo lứt đỏ, yến mạch cán dẹt, hạt quinoa, granola ít đường" },
                    { 7, "Nước ép & Đồ uống healthy", "Nước ép nguyên chất, nước dừa tươi, trà thảo mộc, kombucha" },
                    { 8, "Sữa hạt & Sữa thực vật", "Sữa hạnh nhân, sữa đậu nành nguyên chất, sữa yến mạch, sữa óc chó" },
                    { 9, "Dầu ăn & Gia vị tự nhiên", "Dầu olive extra virgin, dầu dừa ép lạnh, muối hồng, nước mắm cá cơm" },
                    { 10, "Hạt dinh dưỡng & Trái cây sấy", "Hạt điều, hạnh nhân, óc chó, nho khô, xoài sấy dẻo không đường" },
                    { 11, "Snack lành mạnh", "Rong biển sấy giòn, bánh gạo lứt, khoai lang sấy, thanh protein" },
                    { 12, "Thực phẩm chay & Đậu hũ", "Đậu hũ non, chả chay, nấm hương tươi, tempeh, đậu nành rang" },
                    { 13, "Mật ong & Thực phẩm bổ sung", "Mật ong rừng nguyên chất, men vi sinh, bột collagen, tinh bột nghệ" },
                    { 14, "Cà phê & Trà thảo mộc", "Cà phê nguyên chất không đường, trà gừng mật ong, trà hoa cúc, matcha" },
                    { 15, "Thực phẩm đông lạnh sạch", "Rau củ đông lạnh, ức gà hấp, cá viên cá thác lác, bánh bao nhân rau" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
