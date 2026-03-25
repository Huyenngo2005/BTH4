namespace PayrollSystem
{
    public class FullTimeEmployee : Employee
    {
        private double baseSalary;
        private double otHours;
        private double hourlyRate;

        public FullTimeEmployee(string name, double baseSalary, double otHours)
            : base(name, "Full-time")
        {
            this.baseSalary = baseSalary;
            this.otHours = otHours;
            // Giả định đơn giá giờ = lương cứng / 160 giờ làm việc tiêu chuẩn
            this.hourlyRate = baseSalary / 160;
        }

        public override double CalculateSalary()
        {
            double totalGross = baseSalary + (otHours * hourlyRate * 1.5);
            double tax = totalGross * 0.10; // Thuế 10%
            return totalGross - tax;
        }
    }
}