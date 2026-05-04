using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeBonusCalculator
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double MonthlySalary { get; set; }
        public int NumberOfBugsIntroduced { get; set; }
    }

    public class BonusCalculator
    {
        private const double BaseBonus = 10000;
        private const double PremiumRate = 0.15;
        private const int MaxBugDivisor = 10;

        public double CalculateBonus(Employee employee)
        {
            if (employee == null)
                throw new ArgumentNullException(nameof(employee));

            double annualSalary = employee.MonthlySalary * 12;
            double totalBonus = BaseBonus + (annualSalary * PremiumRate);

            int bug = employee.NumberOfBugsIntroduced;

            if (bug <= 0)
                return totalBonus;

            int divisor = Math.Min(bug, MaxBugDivisor);

            return totalBonus / divisor;
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            var emp = new Employee
            {
                Id = 1,
                Name = "Manish",
                MonthlySalary = 50000,
                NumberOfBugsIntroduced = 5
            };

            var calculator = new BonusCalculator();
            double bonus = calculator.CalculateBonus(emp);

            Console.WriteLine($"Employee: {emp.Name}");
            Console.WriteLine($"Monthly Salary: {emp.MonthlySalary}");
            Console.WriteLine($"Bugs Introduced: {emp.NumberOfBugsIntroduced}");
            Console.WriteLine($"Calculated Bonus: {bonus}");

            Console.ReadLine();
        }
    }
}
