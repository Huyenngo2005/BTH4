using System;

namespace PayrollSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            // Thiết lập font hiển thị console (tùy chọn)
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Khởi tạo quản lý với tối đa 10 nhân viên
            PayrollManager manager = new PayrollManager(10);

            // Thêm dữ liệu mẫu
            manager.AddEmployee(new FullTimeEmployee("Nguyễn Văn A", 15000000, 20)); // Lương 15tr, OT 20h
            manager.AddEmployee(new PartTimeEmployee("Trần Thị B", 50000, 100));     // 50k/h, làm 100h
            manager.AddEmployee(new Contractor("Đội Thầu X", 50000000));            // Gói 50tr

            // Xuất bảng lương
            Console.WriteLine("--- HỆ THỐNG QUẢN LÝ LƯƠNG CÔNG TY ---");
            manager.PrintPayroll();

            Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}