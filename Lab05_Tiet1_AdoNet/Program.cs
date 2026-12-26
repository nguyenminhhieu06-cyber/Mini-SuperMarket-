using System;
using Lab05_Tiet1_AdoNet.Exercises;

string connString = @"Server=(localdb)\MSSQLLocalDB;Database=MiniSupermarketDB;Trusted_Connection=True;TrustServerCertificate=True;";

Console.OutputEncoding = System.Text.Encoding.UTF8;

while (true)
{
    Console.WriteLine("\n--- THỰC HÀNH ADO.NET - TIẾT 1 ---");
    Console.WriteLine("1. Bài 1: Đếm sản phẩm (ExecuteScalar)");
    Console.WriteLine("2. Bài 2: Cập nhật tồn kho (ExecuteNonQuery + SqlParameter)");
    Console.WriteLine("3. Bài 3: Đọc danh sách (SqlDataReader)");
    Console.WriteLine("4. Bài 2.2: Đếm sản phẩm theo danh mục (DataTable)");
    Console.WriteLine("0. Thoát");
    Console.Write("Chọn bài: ");

    string? choice = Console.ReadLine()?.Trim();
    switch (choice)
    {
        case "1": Bai1_DemSanPham_Scalar.Run(connString); break;
        case "2": Bai2_CapNhatTonKho_NonQuery.Run(connString); break;
        case "3": Bai3_DocDanhSach_DataReader.Run(connString); break;
        case "4": Bai4_ThongKeDanhMuc_DataTable.Run(connString); break;
        case "0": return;
        default: Console.WriteLine("Lựa chọn không hợp lệ."); break;
    }
}