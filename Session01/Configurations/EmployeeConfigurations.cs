using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Session01.Models;

namespace Session01.Configurations
{
    internal class EmployeeConfigurations : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            //modelBuilder.Entity<Employee>().HasKey(E => E.EmpId);
            builder.Property(E => E.Id)
                .UseIdentityColumn(1, 1);
            #region One To One [Manage]
            //builder.HasOne<Department>()
            //    .WithOne()
            //    .HasForeignKey<Department>(D => D.DepartmentManagerId)
            //    .OnDelete(DeleteBehavior.NoAction);
            //--------------------------
            //builder.HasOne(E => E.ManageDepartment)
            //    .WithOne(D => D.Manager)
            //    .HasForeignKey<Department>(D => D.DepartmentManagerId)
            //    .OnDelete(DeleteBehavior.NoAction);
            #endregion
            #region One To One [Total]
           builder.OwnsOne(E => E.EmployeeAddress, A => A.WithOwner());
            #endregion
            #region One To Many [Total]
            //builder.HasOne(E => E.EmployeeDepartment)
            //    .WithMany(D => D.Employees)
            //    .HasForeignKey(D => D.DepartmentDeptId)
            //    .OnDelete(DeleteBehavior.NoAction);
            #endregion

        }
    }
}
