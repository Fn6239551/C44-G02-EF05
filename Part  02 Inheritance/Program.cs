using Part__02_Inheritance.Models;

namespace Part__02_Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //CRUD => Create / Read / Update / Delete
            using InheritanceDbContext dbContext = new InheritanceDbContext();
            FullTimeEmployee fullTimeEmployee = new FullTimeEmployee()
            {
                Name = "Rana",
                Age = 23,
                Address = "Banha",
                Salary = 1_000,
                StartDate = DateTime.Now

            };
            PartTimeEmployee partTimeEmployee = new PartTimeEmployee()
            {
                Name = "Sara",
                Age = 24,
                Address = "Cairo",
                HourRate = 225,
                CountOfHours = 50,
            };

            #region Add (Create)
            //dbContext.Employees.Add(fullTimeEmployee);//Local
            //dbContext.Add(partTimeEmployee);
            //dbContext.SaveChanges();
            #endregion
            #region TPC
            //var FTEmployee = (from FTE in dbContext.FullTimeEmployees
            //                  select FTE).FirstOrDefault();
            // if(FTEmployee is not null)
            //{
            //    Console.WriteLine($"Name is :{FTEmployee.Name}::: Salary = {FTEmployee.Salary}");
            //}
            //var PTEmployee = dbContext.PartTimeEmployees.FirstOrDefault();
            // if(PTEmployee is not null)
            //{
            //    Console.WriteLine($"Name is : {PTEmployee.Name}::: HourRate:{PTEmployee.HourRate}");
            //}
            #endregion
            #region TPH
            //var Employees = from E in dbContext.Employees
            //                select E;
            //if(Employees is not null)
            //{
            //  foreach(var item in Employees.OfType<FullTimeEmployee>())
            //    {
            //        Console.WriteLine($"Name is :{item.Name}:: Age = {item.Age}::Salary : {item.Salary}");
            //    }
            //}
            #endregion
            #region Local
            #region Example 01
            //var Result = dbContext.Employees.Local.Any(E => E.Age != null);
            ////local => No Request Was Sent To DataBase
            //Console.WriteLine(Result);
            //Console.WriteLine("-----------------------");
            //Result = dbContext.Employees.Any(E => E.Age != null);
            //Console.WriteLine(Result); 
            #endregion
            #region Example 02
            //var Employee = dbContext.Employees.FirstOrDefault();
            // if(Employee is not null)
            //{
            //   // Console.WriteLine(Employee.Age);
            //   Employee.Age = null; //local
            //}
            //var Result = dbContext.Employees.Local.Any(E => E.Age == null);
            ////local => No Request Was Sent To DataBase
            //Console.WriteLine(Result);
            //Console.WriteLine("-----------------------");
            //Result = dbContext.Employees.Any(E => E.Age == null);
            //Console.WriteLine(Result);
            #endregion

            #endregion







        }
    }
}
