using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica_struct_vs_class_enum_nullable
{
    internal class Employee
    {
        public string Name { get; set; }
        public DateTime? HireDate { get; set; }
        public EmploymentStatus Status { get; set; }

        public int GetYearsWorked()
        {
            if (!HireDate.HasValue)
                return -1;

            DateTime currentDate = DateTime.Now;
            int years = currentDate.Year - HireDate.Value.Year;

            if (currentDate.Month < HireDate.Value.Month ||
                (currentDate.Month == HireDate.Value.Month && currentDate.Day < HireDate.Value.Day))
            {
                years--;
            }

            return years;
        }

        public override string ToString()
        {
            string yearsWorkedText = HireDate.HasValue ? GetYearsWorked().ToString() + " лет" : "не указан";
            return $"{Name}, статус: {Status}, стаж: {yearsWorkedText}";
        }
    }
}
