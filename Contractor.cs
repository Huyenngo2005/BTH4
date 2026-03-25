namespace PayrollSystem
{
    public class Contractor : Employee
    {
        private double contractValue;

        public Contractor(string name, double contractValue)
            : base(name, "Contractor")
        {
            this.contractValue = contractValue;
        }

        public override double CalculateSalary()
        {
            // Contractor không khấu trừ thuế tại nguồn
            return contractValue;
        }
    }
}