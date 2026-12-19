using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== NHÓM HÀNG (15) - Healthy Mart =====
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Rau củ hữu cơ", Description = "Rau cải xanh, cà rốt Đà Lạt, bông cải xanh, cà chua bi trồng hữu cơ" },
                new Category { CategoryId = 2, CategoryName = "Trái cây tươi & nhập khẩu", Description = "Táo Envy, nho không hạt, bơ sáp, kiwi vàng, chuối laba" },
                new Category { CategoryId = 3, CategoryName = "Thịt sạch & Gia cầm", Description = "Ức gà phi lê, thịt heo nạc thăn, thịt bò Úc, đùi gà ta" },
                new Category { CategoryId = 4, CategoryName = "Cá & Hải sản tươi", Description = "Cá hồi Na Uy, tôm sú, cá basa phi lê, mực ống tươi" },
                new Category { CategoryId = 5, CategoryName = "Trứng & Sữa tươi", Description = "Trứng gà omega-3, sữa tươi nguyên kem, sữa chua Hy Lạp không đường" },
                new Category { CategoryId = 6, CategoryName = "Gạo & Ngũ cốc nguyên hạt", Description = "Gạo lứt đỏ, yến mạch cán dẹt, hạt quinoa, granola ít đường" },
                new Category { CategoryId = 7, CategoryName = "Nước ép & Đồ uống healthy", Description = "Nước ép nguyên chất, nước dừa tươi, trà thảo mộc, kombucha" },
                new Category { CategoryId = 8, CategoryName = "Sữa hạt & Sữa thực vật", Description = "Sữa hạnh nhân, sữa đậu nành nguyên chất, sữa yến mạch, sữa óc chó" },
                new Category { CategoryId = 9, CategoryName = "Dầu ăn & Gia vị tự nhiên", Description = "Dầu olive extra virgin, dầu dừa ép lạnh, muối hồng, nước mắm cá cơm" },
                new Category { CategoryId = 10, CategoryName = "Hạt dinh dưỡng & Trái cây sấy", Description = "Hạt điều, hạnh nhân, óc chó, nho khô, xoài sấy dẻo không đường" },
                new Category { CategoryId = 11, CategoryName = "Snack lành mạnh", Description = "Rong biển sấy giòn, bánh gạo lứt, khoai lang sấy, thanh protein" },
                new Category { CategoryId = 12, CategoryName = "Thực phẩm chay & Đậu hũ", Description = "Đậu hũ non, chả chay, nấm hương tươi, tempeh, đậu nành rang" },
                new Category { CategoryId = 13, CategoryName = "Mật ong & Thực phẩm bổ sung", Description = "Mật ong rừng nguyên chất, men vi sinh, bột collagen, tinh bột nghệ" },
                new Category { CategoryId = 14, CategoryName = "Cà phê & Trà thảo mộc", Description = "Cà phê nguyên chất không đường, trà gừng mật ong, trà hoa cúc, matcha" },
                new Category { CategoryId = 15, CategoryName = "Thực phẩm đông lạnh sạch", Description = "Rau củ đông lạnh, ức gà hấp, cá viên cá thác lác, bánh bao nhân rau" }
            );

            // ===== KHÁCH HÀNG (3) - theo đề bài tập mở rộng =====
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", MembershipRank = "Vàng", RewardPoints = 150 },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", MembershipRank = "Bạc", RewardPoints = 50 },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", MembershipRank = "Chuẩn", RewardPoints = 10 }
            );
        }
    }
}
