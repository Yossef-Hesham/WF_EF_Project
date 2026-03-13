using ITI_WF.Models;
using Microsoft.EntityFrameworkCore;

namespace ITI_WF.Context
{
    public class ITIContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString =
                "Server=Hesham\\SQLEXPRESS;Database=ITI_WF_project;Trusted_Connection=True;TrustServerCertificate=True";

            optionsBuilder.UseSqlServer(connectionString);
        }

        public DbSet<Topic> Topics { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<InsCourse> InsCourses { get; set; }
        public DbSet<StudCourse> StudCourses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ----------------------------
            // Composite Keys
            // ----------------------------
            modelBuilder.Entity<InsCourse>().HasKey(ic => new { ic.InsId, ic.CrsId });
            modelBuilder.Entity<StudCourse>().HasKey(sc => new { sc.CrsId, sc.StId });

            // ----------------------------
            // Relationships
            // ----------------------------
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Top)
                .WithMany(t => t.Courses)
                .HasForeignKey(c => c.TopId);

            modelBuilder.Entity<Instructor>()
                .HasOne(i => i.Dept)
                .WithMany(d => d.Instructors)
                .HasForeignKey(i => i.DeptId);

            modelBuilder.Entity<Department>()
                .HasOne(d => d.DeptManagerNavigation)
                .WithMany(i => i.Departments)
                .HasForeignKey(d => d.DeptManager);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.Dept)
                .WithMany(d => d.Students)
                .HasForeignKey(s => s.DeptId);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.StSuperNavigation)
                .WithMany(s => s.InverseStSuperNavigation)
                .HasForeignKey(s => s.StSuper);

            modelBuilder.Entity<InsCourse>()
                .HasOne(ic => ic.Ins)
                .WithMany(i => i.InsCourses)
                .HasForeignKey(ic => ic.InsId);

            modelBuilder.Entity<InsCourse>()
                .HasOne(ic => ic.Crs)
                .WithMany(c => c.InsCourses)
                .HasForeignKey(ic => ic.CrsId);

            modelBuilder.Entity<StudCourse>()
                .HasOne(sc => sc.St)
                .WithMany(s => s.StudCourses)
                .HasForeignKey(sc => sc.StId);

            modelBuilder.Entity<StudCourse>()
                .HasOne(sc => sc.Crs)
                .WithMany(c => c.StudCourses)
                .HasForeignKey(sc => sc.CrsId);

            // ----------------------------
            // SEEDING (correct property names & sequence)
            // ----------------------------

            // Topics first
            modelBuilder.Entity<Topic>().HasData(
                new Topic { TopId = 1, TopName = "Programming" },
                new Topic { TopId = 2, TopName = "Databases" },
                new Topic { TopId = 3, TopName = "Networking" }
            );

            // Instructors (IDs match DeptManager references)
            modelBuilder.Entity<Instructor>().HasData(
                new Instructor { InsId = 1, InsName = "Ali Ahmed", InsDegree = "PhD", Salary = 5000, DeptId = null },
                new Instructor { InsId = 2, InsName = "Sara Mohamed", InsDegree = "MSc", Salary = 4000, DeptId = null }
            );

            // Departments (reference Instructors)
            modelBuilder.Entity<Department>().HasData(
                new Department { DeptId = 1, DeptName = "CS", DeptDesc = "Computer Science", DeptLocation = "Building A", DeptManager = 1 },
                new Department { DeptId = 2, DeptName = "IT", DeptDesc = "Information Technology", DeptLocation = "Building B", DeptManager = 2 }
            );

            // Courses (reference Topics)
            modelBuilder.Entity<Course>().HasData(
                new Course { CrsId = 1, CrsName = "C# Basics", CrsDuration = 30, TopId = 1 },
                new Course { CrsId = 2, CrsName = "SQL Server", CrsDuration = 25, TopId = 2 },
                new Course { CrsId = 3, CrsName = "Networking 101", CrsDuration = 20, TopId = 3 }
            );

            // Students (reference Departments & Supervisor)
            modelBuilder.Entity<Student>().HasData(
                new Student { StId = 1, StFname = "Mohamed", StLname = "Ali", StAddress = "Cairo", StAge = 22, DeptId = 1 },
                new Student { StId = 2, StFname = "Ahmed", StLname = "Hassan", StAddress = "Alexandria", StAge = 21, DeptId = 2, StSuper = 1 }
            );

            // InsCourse (reference Instructors & Courses)
            modelBuilder.Entity<InsCourse>().HasData(
                new InsCourse { InsId = 1, CrsId = 1, Evaluation = "Excellent" },
                new InsCourse { InsId = 2, CrsId = 2, Evaluation = "Good" }
            );

            // StudCourse (reference Students & Courses)
            modelBuilder.Entity<StudCourse>().HasData(
                new StudCourse { StId = 1, CrsId = 1, Grade = 95 },
                new StudCourse { StId = 2, CrsId = 2, Grade = 88 }
            );

            base.OnModelCreating(modelBuilder);
        }
    }
    }