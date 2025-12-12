using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using task_efc.models;

namespace task_efc
{
    internal class appliactionDBContext:DbContext
    {
        public DbSet<Student> students { get; set; }
        public DbSet<Courses> courses { get; set; }
        public DbSet<Resourses> Resourses { get; set; }
        public DbSet<student_course> student_Courses { get; set; }
        public DbSet<HomeWork_Sub> homeWork_Submission { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
           optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=student_system;Integrated Security=True;TrustServerCertificate=True");
        }

    }
}
