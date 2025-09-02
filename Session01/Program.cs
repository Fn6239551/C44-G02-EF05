using Session01.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using RouteCompanyDbContext _dbContext = new RouteCompanyDbContext();
            //RouteCompanySeeding.DataSeeding(_dbContext);
            #region Loading Related Data
            //var EmployeeWithDepartment = _dbContext.Employees.FirstOrDefault(E => E.Id == 1);
            //if (EmployeeWithDepartment is not null)
            //{
            //    Console.WriteLine($"EmployeeName:{EmployeeWithDepartment.Name}");
            //    Console.WriteLine($"DepartmentId:{EmployeeWithDepartment.DepartmentDeptId}");
            //    Console.WriteLine($"DepartmentName:{EmployeeWithDepartment.EmployeeDepartment?.DeptName}");
            //}
            #region Egar Loading
            //var EmployeeWithDepartment = _dbContext.Employees.Include(E=>E.EmployeeDepartment).FirstOrDefault(E => E.Id == 1);

            //if (EmployeeWithDepartment is not null)
            //{
            //    Console.WriteLine($"EmployeeName:{EmployeeWithDepartment.Name}");
            //    Console.WriteLine($"DepartmentId:{EmployeeWithDepartment.DepartmentDeptId}");
            //    Console.WriteLine($"DepartmentName:{EmployeeWithDepartment.EmployeeDepartment?.DeptName}");
            //}
            #endregion
            #region Explicict Loading
            #region Example 01
            //var EmployeeWithDepartment = _dbContext.Employees.FirstOrDefault(E => E.Id == 1);

            //if (EmployeeWithDepartment is not null)
            //{
            //    Console.WriteLine($"EmployeeName:{EmployeeWithDepartment.Name}");
            //    Console.WriteLine($"DepartmentId:{EmployeeWithDepartment.DepartmentDeptId}");
            //    _dbContext.Entry(EmployeeWithDepartment).Reference(E => E.EmployeeDepartment).Load();
            //    Console.WriteLine($"DepartmentName:{EmployeeWithDepartment.EmployeeDepartment?.DeptName}");
            //} 
            #endregion
            #region Example 02

            //var DepartmentWithEmployees = _dbContext.Departments.FirstOrDefault(D => D.DeptId == 1);
            //if(DepartmentWithEmployees is not null)
            //{
            //    Console.WriteLine($"DepartmentName:{DepartmentWithEmployees.DeptName}");
            //    _dbContext.Entry(DepartmentWithEmployees).Collection(D => D.Employees).Load();
            //    foreach( var employee in DepartmentWithEmployees.Employees)
            //    {
            //        Console.WriteLine(employee.Name);
            //    }
            //}
            #endregion
            #endregion

            #endregion
            #region Join [join()]
            #region Department That Has Employee
            //var Result = _dbContext.Departments.Join
            //    (_dbContext.Employees,
            //    D => D.DeptId,
            //    E => E.DepartmentDeptId,
            //    (D, E) => new
            //    {
            //        EmployeeId = E.Id,
            //        EmployeeName = E.Name,
            //        DepartmentId = D.DeptId,
            //        DepartmentName = D.DeptName,
            //    });
            //  var Result = from D in _dbContext.Departments
            //               join E in _dbContext.Employees
            //               on D.DeptId equals E.DepartmentDeptId
            //               select new
            //               {
            //                   EmployeeId = E.Id,
            //                   EmployeeName = E.Name,
            //                   DepartmentId = D.DeptId,
            //                   DepartmentName = D.DeptName,
            //               };
            //foreach(var item in Result)
            //  {
            //      Console.WriteLine(item);
            //  }
            #endregion
            #endregion
            #region Group Join
            #region Example 01
            //var Result = _dbContext.Departments.GroupJoin
            //   (_dbContext.Employees,
            //   D => D.DeptId,
            //   E => E.DepartmentDeptId,
            //  (D, Employees) => new
            //  {
            //      Department = D,
            //      Employees

            //  });
            //  foreach(var item in Result)
            //{
            //    Console.WriteLine($"DepartmentId:= {item.Department.DeptId}--DepartmentName:{item.Department.DeptName}");
            //    foreach( var emp in item.Employees)
            //    {
            //        Console.WriteLine($"================={emp.Name}");
            //    }
            //}
            #endregion
            #endregion
            #region Cross Join
            //var Result = from E in _dbContext.Employees
            //             from D in _dbContext.Departments
            //             select new
            //             {
            //                 E.Name,
            //                 D.DeptName
            //             };
            // foreach(var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion




        }
    }

    }

