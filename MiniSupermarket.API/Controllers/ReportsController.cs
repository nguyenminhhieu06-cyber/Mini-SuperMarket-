/*
 * Ho ten sinh vien: Nguyen Van Teo
 * Ma sinh vien: 123456789
 * Ngay tao: 15/09/2026
 * Mo ta: Controller ADO.NET thuc thi Stored Procedure xuat bao cao ca ban
 */
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;
using System.Data;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        // Dependency Injection lay chuoi ket noi tu appsettings.json
        public ReportsController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // =========================================================================
        // GET: api/reports/revenue-by-cashier
        // Chuc nang: Goi Stored Procedure sp_GetRevenueByCashier qua SqlDataReader
        // =========================================================================
        [HttpGet("revenue-by-cashier")]
        public IActionResult GetRevenueByCashier()
        {
            var reportList = new List<CashierRevenueDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            // 1. Khoi tao SqlConnection trong khoi using dam bao tu dong dong ket noi
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // 2. Gan CommandText la CHINH XAC ten Stored Procedure tren SQL Server
                using (SqlCommand command = new SqlCommand("sp_GetRevenueByCashier", connection))
                {
                    // 3. DIEM KHOA HOC QUAN TRONG: Thiet lap CommandType la StoredProcedure
                    // Neu thieu dong nay, SQL Server se hieu nham day la chuoi SQL thuong va bao loi cu phap!
                    command.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        // 4. Mo ket noi vat ly toi SQL Server
                        connection.Open();

                        // 5. Thuc thi bang ExecuteReader(): Nhan ve luong du lieu forward-only
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            // 6. Vong lap doc tung dong ket qua cua Stored Procedure
                            while (reader.Read())
                            {
                                // Anh xa tung cot du lieu tu reader vao doi tuong DTO
                                var item = new CashierRevenueDto
                                {
                                    CashierUsername = reader["CashierUsername"].ToString() ?? string.Empty,
                                    TotalOrders = Convert.ToInt32(reader["TotalOrders"]),
                                    TotalRevenue = Convert.ToDecimal(reader["TotalRevenue"]),
                                    TotalPointsAwarded = reader["TotalPointsAwarded"] != DBNull.Value 
                                        ? Convert.ToInt32(reader["TotalPointsAwarded"]) 
                                        : 0
                                };

                                reportList.Add(item);
                            }
                        } // reader tu dong Close() tai day
                    }
                    catch (SqlException ex)
                    {
                        // Bat loi neu quen tao Stored Procedure tren CSDL hoac sai chuoi ket noi
                        return StatusCode(500, new 
                        { 
                            success = false,
                            message = "Lỗi thực thi Stored Procedure trên SQL Server: " + ex.Message 
                        });
                    }
                }
            } // connection tu dong Close() va Dispose() tai day

            // 7. Tra ve ma 200 OK kem danh sach bao cao da tong hop
            return Ok(new
            {
                success = true,
                generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                totalCashiers = reportList.Count,
                grandTotalRevenue = reportList.Sum(x => x.TotalRevenue),
                data = reportList
            });
        }

        // Bài 3.1: GET api/reports/revenue-by-date?fromDate=2026-01-01&toDate=2026-12-31
        [HttpGet("revenue-by-date")]
        public IActionResult GetRevenueByDate(DateTime fromDate, DateTime toDate)
        {
            if (fromDate > toDate) return BadRequest(new { message = "fromDate phải nhỏ hơn hoặc bằng toDate" });

            var list = new List<object>();
            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")!);
            using var command = new SqlCommand("sp_GetRevenueByDateRange", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = fromDate.Date;
            // Lấy trọn ngày cuối
            command.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = toDate.Date.AddDays(1).AddSeconds(-1);
            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new
                {
                    cashierUsername = reader["CashierUsername"].ToString(),
                    totalOrders = Convert.ToInt32(reader["TotalOrders"]),
                    totalRevenue = Convert.ToDecimal(reader["TotalRevenue"])
                });
            }
            return Ok(list);
        }

        // Bài 3.2: GET api/reports/top5-products
        [HttpGet("top5-products")]
        public IActionResult GetTop5Products()
        {
            var list = new List<object>();
            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")!);
            using var command = new SqlCommand("sp_GetTop5SellingProducts", connection);
            command.CommandType = CommandType.StoredProcedure;
            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new
                {
                    productId = Convert.ToInt32(reader["ProductId"]),
                    productName = reader["ProductName"].ToString(),
                    totalSold = Convert.ToInt32(reader["TotalSold"])
                });
            }
            return Ok(list);
        }
    }
}
