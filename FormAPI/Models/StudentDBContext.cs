using Microsoft.EntityFrameworkCore;

namespace FormAPI.Models
{
    public class StudentDBContext : DbContext
    {
        public StudentDBContext(DbContextOptions<StudentDBContext> options) : base(options) { }
        public DbSet<Student> Student { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>(entity =>
            {
                entity.ToTable("Student");
                entity.Property(e => e.City).HasMaxLength(100);
                entity.Property(e => e.Course).HasMaxLength(100);
                entity.Property(e => e.FatherName).HasMaxLength(100);
                entity.Property(e => e.Name).HasMaxLength(100);
                entity.Property(e => e.PhoneNumber).HasMaxLength(15);
            });
        }
    }
}
