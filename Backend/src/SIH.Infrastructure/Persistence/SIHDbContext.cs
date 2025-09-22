using Microsoft.EntityFrameworkCore;
using SIH.Domain.Entities;

namespace SIH.Infrastructure.Persistence
{
    public class SIHDbContext : DbContext
    {
        public SIHDbContext(DbContextOptions<SIHDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<ContactDetail> ContactDetails => Set<ContactDetail>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<UserRole> UserRoles => Set<UserRole>();
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Subject> Subjects => Set<Subject>();
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Guardian> Guardians => Set<Guardian>();
        public DbSet<Admission> Admissions => Set<Admission>();
        public DbSet<Hostel> Hostels => Set<Hostel>();
        public DbSet<Room> Rooms => Set<Room>();
        public DbSet<HostelAllocation> HostelAllocations => Set<HostelAllocation>();
        public DbSet<Fee> Fees => Set<Fee>();
        public DbSet<Book> Library => Set<Book>();
        public DbSet<BookIssue> BookIssues => Set<BookIssue>();
        public DbSet<Exam> Exams => Set<Exam>();
        public DbSet<Result> Results => Set<Result>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SIHDbContext).Assembly);
        }
    }
}