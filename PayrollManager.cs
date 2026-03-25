using System;

namespace PayrollSystem
{
    public class PayrollManager
    {
        // Sử dụng một mảng kiểu Employee[] để quản lý chung
        private Employee[] employeeList;
        private int currentIndex;

        public PayrollManager(int size)
        {
            employeeList = new Employee[size];
            currentIndex = 0;
        }

        // Chức năng thêm nhân viên
        public void AddEmployee(Employee emp)
        {
            if (currentIndex < employeeList.Length)
            {
                employeeList[currentIndex] = emp;
                currentIndex++;
            }
            else
            {
                Console.WriteLine("Danh sách nhân viên đã đầy!");
            }
        }

        // Xuất bảng lương tổng hợp
        public void PrintPayroll()
        {
            double totalCompanyCost = 0;

            Console.WriteLine("\n{0,-20} | {1,-12} | {2,-15}", "Tên Nhân Viên", "Loại", "Lương Thực Nhận");
            Console.WriteLine(new string('-', 55));

            for (int i = 0; i < currentIndex; i++)
            {
                double salary = employeeList[i].CalculateSalary();
                totalCompanyCost += salary;

                Console.WriteLine("{0,-20} | {1,-12} | {2,15:N0} VNĐ",
                    employeeList[i].GetName(),
                    employeeList[i].GetEmployeeType(),
                    salary);
            }

            Console.WriteLine(new string('-', 55));
            Console.WriteLine("TỔNG CHI PHÍ CÔNG TY PHẢI TRẢ: {0:N0} VNĐ", totalCompanyCost);
        }
    }
}