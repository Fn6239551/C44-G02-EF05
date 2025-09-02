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
    internal class DepartmentConfigurations : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            //modelBuilder.Entity<Department>().ToTable("Departments", "Sales");
            builder.HasKey(D => D.DeptId);
            builder.Property(D => D.DeptId)
            // .ValueGeneratedNever();//Disable Identity Constraint
               .UseIdentityColumn(1, 1);
            builder.Property(d => d.DeptName)
                .HasColumnName("DepartmentName").HasColumnType("varchar")
                .HasMaxLength(50)
                .IsRequired(false);
            builder.Property(D => D.DateOfCreation)
              // .HasDefaultValue("12-8-2025");
              .HasDefaultValueSql("GETDATE()");
            // .HasComputedColumnSql("GETDATE()");
            #region One To One [Manage]
            //builder.HasOne<Employee>()
            //    .WithOne()
            //    .HasForeignKey<Department>(D => D.DepartmentManagerId);
            //---------------------
            //builder.HasOne(D => D.Manager)
            //  .WithOne(E => E.ManageDepartment)
            //  .HasForeignKey<Department>(D => D.DepartmentManagerId)
            //  .OnDelete(DeleteBehavior.NoAction);
            #endregion
            // builder.OwnsOne(D => D.DepartmentAddress, A => A.WithOwner());
            #region One To Many [Total]
            builder.HasMany(D => D.Employees)
                .WithOne(E => E.EmployeeDepartment)
                .HasForeignKey(D => D.DepartmentDeptId)
                .OnDelete(DeleteBehavior.NoAction);
            #endregion
        }
    }
}
