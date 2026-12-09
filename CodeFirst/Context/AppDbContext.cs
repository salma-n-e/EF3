using CodeFirst.Entities;
using CodeFirst.enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace CodeFirst
{
    public class AppDbContext : DbContext
    {
        public DbSet<Instructor> Instructors => Set<Instructor>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=OnlineLearningDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
           
            modelBuilder.Entity<Instructor>().HasData(
                new Instructor { Id = 1, FullName = "Ahmed Ali", Email = "ahmed@platform.com", Bio = "Senior .NET Developer", JoinedDate = new DateTime(2024, 1, 10) },
                new Instructor { Id = 2, FullName = "Sara Mahmoud", Email = "sara@platform.com", Bio = "Database Architect", JoinedDate = new DateTime(2024, 3, 15) }
            );

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Programming", Description = "Software development", ParentCategoryId = null },
                new Category { Id = 2, Name = "Backend", Description = "Server-side development", ParentCategoryId = 1 },
                new Category { Id = 3, Name = "ASP.NET", Description = ".NET Web APIs and MVC", ParentCategoryId = 2 }
            );

            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, Title = "EF Core Mastery", Price = 500m, Level = CourseLevel.Intermediate, IsPublished = true, PublishedDate = new DateTime(2025, 1, 1), InstructorId = 1, CategoryId = 3 },
                new Course { Id = 2, Title = "SQL Server Internals", Price = 750m, Level = CourseLevel.Advanced, IsPublished = false, PublishedDate = null, InstructorId = 2, CategoryId = 2 }
            );

            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, FullName = "Salma Khaled", Email = "salma@student.com", DateOfBirth = new DateTime(2005, 5, 12) },
                new Student { Id = 2, FullName = "Omar Hassan", Email = "omar@student.com", DateOfBirth = new DateTime(2004, 8, 20) }
            );

            modelBuilder.Entity<Enrollment>().HasData(
                new Enrollment { StudentId = 1, CourseId = 1, EnrollmentDate = new DateTime(2025, 2, 1), Progress = 40, Status = EnrollmentStatus.Active, FinalGrade = null }
            );
        }
    }
}
