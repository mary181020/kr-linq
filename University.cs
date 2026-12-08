using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace kr3linq
{
    [Table("students")]
    public class Student
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Column("group_name")]
        public string GroupName { get; set; } = string.Empty;

        public List<Enrollment> Enrollments { get; set; } = new();
    }

    [Table("courses")]
    public class Course
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("title")]
        public string Title { get; set; } = string.Empty;

        [Column("credits")]
        public short Credits { get; set; }

        [Column("teacher")]
        public string Teacher { get; set; } = string.Empty;

        public List<Enrollment> Enrollments { get; set; } = new();
    }

    [Table("enrollments")]
    public class Enrollment
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("student_id")]
        public int StudentId { get; set; }

        [Column("course_id")]
        public int CourseId { get; set; }

        [Column("grade")]
        public short? Grade { get; set; }

        public Student? Student { get; set; }
        public Course? Course { get; set; }
    }

    public class UniversityContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                string connectionString = "Host=localhost;Port=5432;Database=university_db;Username=postgres;Password=;";
                optionsBuilder.UseNpgsql(connectionString);
            }
        }
    }
}