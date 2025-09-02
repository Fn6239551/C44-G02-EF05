using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session01.Models
{
    public class Department
    {
        [Key]
        public int DeptId { get; set; }
        public string DeptName { get; set; }
         public DateOnly DateOfCreation { get; set; }
        #region One To One [Manage
        // ManagerId , EmployeeId 
        // public int ManagerId { get; set; }
       //[ForeignKey(nameof(Manager))]
       //public int DepartmentManagerId { get; set; }
       // [InverseProperty(nameof(Employee.ManageDepartment))]
       //public Employee Manager { get; set; } = null!;
        #endregion
        //public Address DepartmentAddress { get; set; }
        #region One To Many [Toatl]
        [InverseProperty(nameof(Employee.EmployeeDepartment))]
        public virtual ICollection<Employee> Employees { get; set; } = new HashSet<Employee>(); 
        #endregion

    }
}
