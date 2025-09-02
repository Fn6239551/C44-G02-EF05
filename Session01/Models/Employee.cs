using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session01.Models
{
    //[Table("Employees")]
    public class Employee
    {
        //[Key]
        public int Id { get; set; }
        [Required]
        [Column("EmployeeName",TypeName ="varchar")]
        [MaxLength(50,ErrorMessage ="Name Of EmployeeMustBe Less Than 50 Char")]
        //MaxLength => Will Be Mapped
        //Application Validation [Backend Validation] Will Not Be Mapped
        //[MinLength(3,ErrorMessage ="Name Must Be More Than 3")]
        //Will Not mapped
       // [StringLength(50,MinimumLength =3)]
       
        public string Name { get; set; }
        [Required]
        [Range(25,40)]//Will Not Be Mapped
        [AllowedValues(25,26)]
        [DeniedValues(25,26)]
        public int Age { get; set; }
        public decimal Salary { get; set; }
        [Phone]
        [DataType(DataType.PhoneNumber)]//To Display Value As Phone Number
         public string PhoneNumber { get; set; }
        [EmailAddress]
        [DataType(DataType.EmailAddress)]
        public string EmailAddress { get; set; }
        [NotMapped]
        public int Test { get; set; }
        #region  One To One [Manage]
        //[InverseProperty(nameof(Department.Manager))]
        //public Department? ManageDepartment { get; set; }
        #endregion
        #region One To One [Total]
       public Address EmployeeAddress { get; set; }
        #endregion
        #region One To Many [Total]
        //[ForeignKey(nameof(EmployeeDepartment))]
        public int DepartmentDeptId { get; set; }
        [InverseProperty(nameof(Department.Employees))]
        public virtual Department EmployeeDepartment { get; set; } = null!;
        #endregion

    }
}
