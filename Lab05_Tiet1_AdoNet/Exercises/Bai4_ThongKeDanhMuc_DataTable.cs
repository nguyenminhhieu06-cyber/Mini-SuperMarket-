using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises
{
    public static class Bai4_ThongKeDanhMuc_DataTable
    {
        public static void Run(string connString)
        {
            Console.WriteLine("=== BÀI 2.2: SỐ SẢN PHẨM THEO DANH MỤC (DataTable) ===");
            try
            {
                var table = new DataTable();
                using (var connection = new SqlConnection(connString))
                using (var adapter = new SqlDataAdapter(
                    "SELECT CategoryId, COUNT(*) AS Total FROM Products GROUP BY CategoryId", connection))
                {
                    adapter.Fill(table); // Fill tự mở và tự đóng kết nối
                }

                foreach (DataRow row in table.Rows)
                {
                    Console.WriteLine($"Danh mục {row["CategoryId"]}: {row["Total"]} sản phẩm");
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"[LỖI SQL]: {ex.Message}");
            }
        }
    }
}
