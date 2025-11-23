using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public enum EmploymentStatus
{
    Active,
    OnLeave,
    Terminated
}
[Flags]
public enum FileAccess
{
    None = 0,
    Read = 1,
    Write = 2,
    Execute = 4
}
namespace practica_struct_vs_class_enum_nullable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Задание 1
            var c1 = new Color(255, 128, 0);
            var c2 = c1;
            c2.R = 100;
            Console.WriteLine(c1);
            Console.WriteLine(c2);
            Console.WriteLine();

            // Задание 2
            var order1 = new Order { id = 1001, total = 1500.50m };
            var order2 = order1;
            order2.total = 2000.0m;
            Console.WriteLine(order2.total);
            Console.WriteLine();

            // Задание 3
            var f = new File { Permissions = FileAccess.Read | FileAccess.Write };
            Console.WriteLine(f.CanRead());  
            Console.WriteLine(f.CanWrite());
            Console.WriteLine();

            // Задание 4
            var w1 = new Weather(city: "Москва", temperature: 22.5);
            var w2 = new Weather(city: "Сочи", temperature: null);

            Console.WriteLine(w1); 
            Console.WriteLine(w2); 
            Console.WriteLine(w2.Temperature ?? -999); 
            Console.WriteLine();

            //Задание 5
            var emp = new Employee
            {
                Name = "Пётр",
                HireDate = new DateTime(2020, 3, 15),
                Status = EmploymentStatus.Active
            };
            Console.WriteLine(emp.GetYearsWorked()); 
            emp.HireDate = null;
            Console.WriteLine(emp.GetYearsWorked()); 
            Console.WriteLine(emp); 
            Console.ReadKey();
        }
    }
}
