using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Session01.DbContexts;
using Session01.Models;

namespace Session01
{
    public  static class RouteCompanySeeding
    {
        public static bool DataSeeding(RouteCompanyDbContext dbContext)
        {
            try
            {
                #region Department
                if(!dbContext.Departments.Any())
                {
                    var DepartmentsData = File.ReadAllText("Files\\departments.json");
                    var Departments = JsonSerializer.Deserialize<List<Department>>(DepartmentsData);
                    if(Departments?.Count>0)
                    {
                        dbContext.AddRange(Departments);//Local
                        dbContext.SaveChanges();
                    }
                    return false;
                }

                #endregion
                #region Employee
                if (!dbContext.Employees.Any())
                {
                    var EmployeesData = File.ReadAllText("Files\\employees.json");
                    var Employees = JsonSerializer.Deserialize<List<Employee>>(EmployeesData);
                    if (Employees?.Count > 0)
                    {
                        dbContext.AddRange(Employees);//Local
                        dbContext.SaveChanges();
                    }
                    return false;
                }

                #endregion
                return false;
            }
             
             catch
            {
                return false;
            }

        }
    }
}
