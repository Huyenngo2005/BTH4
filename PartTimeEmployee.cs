namespace PayrollSystem
{
    public class PartTimeEmployee : Employee
    {
        private double hourlyRate;
        private double workingHours;

        public PartTimeEmployee(string name, double hourlyRate, double workingHours)
            : base(name, "Part-time")
        {
            this.hourlyRate = hourlyRate;
            this.workingHours = workingHours;
        }

        public override double CalculateSalary()
        {
            double totalGross = workingHours * hourlyRate;
            double tax = totalGross * 0.05; // Thuế 5%
            return totalGross - tax;
        }
    }
}