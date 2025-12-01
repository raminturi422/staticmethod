using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace staticmethod
{
    internal class Program
    { 
        class Employee
        {
            int Eid;
            string Ename;
            decimal Esal;
            static string CompanyName;
            static string CompanyAddress;
            static Employee()
            {
                CompanyName = "TechCode Inc";
                CompanyAddress = "123 Tech Street, Silicon Vally";
            }
            internal Employee(int eid, string ename, decimal esal)
            {
                Eid = eid;
                Ename = ename;
                Esal = esal;
            }
            static internal void DisplayCompanyInfo()
            {
                Console.WriteLine("Company Name: " + CompanyName);
                Console.WriteLine("Company Address: " + CompanyAddress);
            }
            internal void DisplayEmployeeInfo()
            {
                Console.WriteLine("Employee id: " + Eid);
                Console.WriteLine("Employee Name: " + Ename);
                Console.WriteLine("Employee Salary: " + Esal);
            }
        }
        static void Main(string[] args)
        {
            Employee emp1 = new Employee(101, "Ram", 45000);
            emp1.DisplayEmployeeInfo();
            Employee emp2 = new Employee(102, "Syam", 50000);
            emp2.DisplayEmployeeInfo();
            Employee.DisplayCompanyInfo();
        }
    }
}
