using System;

namespace PayrollSystem
{
    // Tính Đa hình: Xây dựng lớp trừu tượng Employee
    public abstract class Employee
    {
        // Tính Đóng gói: các thuộc tính để ở phạm vi protected
        protected string name;
        protected string type;

        public Employee(string name, string type)
        {
            this.name = name;
            this.type = type;
        }

        public string GetName() => name;
        public string GetEmployeeType() => type;

        // Sử dụng phương thức abstract để tính lương (bắt buộc lớp con thực thi)
        public abstract double CalculateSalary();
    }
}