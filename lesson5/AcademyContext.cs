using Microsoft.EntityFrameworkCore;
using lesson5;

namespace AcademyApp.Data
{
    public class AcademyContext : DbContext
    {
        public DbSet<Groups> Groups { get; set; }
        public DbSet<Departments> Departments { get; set; }
        public DbSet<Faculties> Faculties { get; set; }
        public DbSet<Teachers> Teachers { get; set; }
        public DbSet<Students> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=localhost;Database=Academy;User Id=sa;Password=StrongPassw0rd;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Group
            modelBuilder.Entity<Groups>()
                .Property(x => x.Id)
                .HasColumnName("GroupId")
                .IsRequired()
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Groups>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<Groups>()
                .Property(x => x.Name)
                .IsRequired()
                .HasColumnType("nvarchar(10)");

            modelBuilder.Entity<Groups>()
                .HasIndex(x => x.Name)   
                .IsUnique();

            modelBuilder.Entity<Groups>()
                .Property(x => x.Rating)
                .IsRequired()
                .HasColumnType("int");

            modelBuilder.Entity<Groups>()
                .HasCheckConstraint("CK_Rating", "Rating >= 0 AND Rating <= 5");
            modelBuilder.Entity<Groups>()
                .Property(x => x.Year)
                .IsRequired()
                .HasColumnType("int");
            modelBuilder.Entity<Groups>()
                .HasCheckConstraint("CK_Year", "Year >= 1 AND Year <= 5");
            //Department
            modelBuilder.Entity<Departments>()
                .Property(x => x.Id)
                .HasColumnName("DepartmentId")
                .IsRequired()
                .ValueGeneratedOnAdd()
                .HasColumnType("int");
            modelBuilder.Entity<Departments>()
                .HasKey(x => x.Id);
            modelBuilder.Entity<Departments>()
                .Property(x => x.Name)
                .IsRequired()
                .HasColumnType("nvarchar(100)");
            modelBuilder.Entity<Departments>()
                .HasIndex(x => x.Name)
                .IsUnique();
            modelBuilder.Entity<Departments>()
                .Property(x => x.Financing)
                .IsRequired()
                .HasColumnType("money")
                .HasDefaultValue(0);
            modelBuilder.Entity<Departments>()
                .HasCheckConstraint("CK_Financing", "Financing >= 0");
            //Faculties
            modelBuilder.Entity<Faculties>()
                .Property(x => x.Id)
                .HasColumnName("FacultyId")
                .IsRequired()
                .ValueGeneratedOnAdd()
                .HasColumnType("int");
            modelBuilder.Entity<Faculties>()
                .HasKey(x => x.Id);
            modelBuilder.Entity<Faculties>()
                .Property(x => x.Name)
                .IsRequired()
                .HasColumnType("nvarchar(100)");
            modelBuilder.Entity<Faculties>()
                .HasIndex(x => x.Name)
                .IsUnique();
            //Teachers
            modelBuilder.Entity<Teachers>()
                .Property(x => x.Id)
                .HasColumnName("TeacherId")
                .IsRequired()
                .ValueGeneratedOnAdd()
                .HasColumnType("int");
            modelBuilder.Entity<Teachers>()
                .HasKey(x => x.Id);
            modelBuilder.Entity<Teachers>()
                .Property(x => x.Name)
                .HasColumnName("FirstName")
                .IsRequired()
                .HasColumnType("nvarchar(max)");
            modelBuilder
                .Entity<Teachers>()
                .Property(x => x.Surname)
                .HasColumnName("LastName")
                .IsRequired()
                .HasColumnType("nvarchar(max)");
            modelBuilder.Entity<Teachers>()
                .Property(x=>x.EmploymentDate)
                .IsRequired()
                .HasColumnType("date");
            modelBuilder.Entity<Teachers>()
                .HasCheckConstraint("CK_EmploymentDate", "EmploymentDate >= '1990-01-01'");

            modelBuilder
                .Entity<Teachers>()
                .Property(x => x.Premium)
                .IsRequired()
                .HasDefaultValue("0")
                .HasColumnType("money");
            modelBuilder.Entity<Teachers>()
                .Property(x => x.Salary)
                .IsRequired()
                .HasColumnType("money");
            modelBuilder.Entity<Teachers>()
                .HasCheckConstraint("CK_Salary", "Salary >= 0 ");
            //Students
            modelBuilder.Entity<Students>()
                .Property(x => x.Id)
                .HasColumnName("StudentId")
                .IsRequired()
                .ValueGeneratedOnAdd()
                .HasColumnType("int");
            modelBuilder
                .Entity<Students>()
                .HasKey(x => x.Id);
            modelBuilder
                .Entity<Students>()
                .Property(x => x.Name)
                .HasColumnName("FirstName")
                .IsRequired()
                .HasColumnType("nvarchar(max)");
            modelBuilder
                .Entity<Students>()
                .Property(x => x.Surname)
                .HasColumnName("LastName")
                .IsRequired()
                .HasColumnType("nvarchar(max)");
        }
    }
}