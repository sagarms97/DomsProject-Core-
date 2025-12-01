using DMS.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.DataAccess.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
        {

        }
        // DbSet<ModelName>  TableName  {get; set;}
        public DbSet<DepartmentMaster> DepartmentMasters { get; set; }
        public DbSet<DeptMembers> DepartmentMemberMaster { get; set; }
        public DbSet<InwardMaster> InwardMaster { get; set; }
        public DbSet<Year> AcademicYear { get; set; }
        public DbSet<OutwardMaster> OutwardMaster { get; set; }
        public DbSet<ForwardDepartment> ForwardDepartments { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // when you have more foreign keys in a table  then EF Core through Delete Cascade Error. 
            // then you need to add this code
            modelBuilder.Entity<ForwardDepartment>()
        .HasOne(f => f.InwardMaster)
        .WithMany()
        .HasForeignKey(f => f.InwardID)
        .OnDelete(DeleteBehavior.Restrict);   //Do NOT delete child records automatically. Let the developer handle it.

            modelBuilder.Entity<ForwardDepartment>()
                .HasOne(f => f.DepartmentMaster)
                .WithMany()
                .HasForeignKey(f => f.DepartmentID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ForwardDepartment>()
                .HasOne(f => f.DeptMembers)
                .WithMany()
                .HasForeignKey(f => f.MemberID)
                .OnDelete(DeleteBehavior.Restrict);
        }


    }
}
