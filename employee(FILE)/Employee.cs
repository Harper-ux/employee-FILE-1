using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace employee_FILE_
{
    public abstract class Employee
    {
        public string Name { get; set; }
        public abstract string PayType { get; }
        public abstract double WeeklyPay { get; }
        public abstract string ToFileString(string delimiter);
    }

    public class SalaryEmployee : Employee
    {
        public double WeeklySalary { get; set; }
        public override string PayType => "Salary";
        public override double WeeklyPay => WeeklySalary;
        public override string ToFileString(string d) =>
            $"{Name}{d}{PayType}{d}{WeeklySalary.ToString(CultureInfo.InvariantCulture)}";
    }

    public class HourlyEmployee : Employee
    {
        public double Rate { get; set; }
        public double Hours { get; set; }
        public override string PayType => "Hourly";
        public override double WeeklyPay => Rate * Hours;
        public override string ToFileString(string d) =>
            $"{Name}{d}{PayType}{d}{Rate.ToString(CultureInfo.InvariantCulture)}{d}{Hours.ToString(CultureInfo.InvariantCulture)}";
    }

    public class CommissionEmployee : Employee
    {
        public double BaseSales { get; set; }
        public double CommissionPct { get; set; } // 0.12 means 12%
        public override string PayType => "Commission";
        public override double WeeklyPay => BaseSales * CommissionPct;
        public override string ToFileString(string d) =>
            $"{Name}{d}{PayType}{d}{BaseSales.ToString(CultureInfo.InvariantCulture)}{d}{CommissionPct.ToString(CultureInfo.InvariantCulture)}";
    }
}
