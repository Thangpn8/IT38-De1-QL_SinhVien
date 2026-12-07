using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using QLSinhVien.Infrastructure;
using QLSinhVien.Models;

namespace QLSinhVien.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Cohort> Cohorts => Set<Cohort>();
    public DbSet<ClassRoom> ClassRooms => Set<ClassRoom>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.HasDbFunction(typeof(PortalSearch).GetMethod(nameof(PortalSearch.Contains))!)
            .HasName(PortalSearch.FunctionName);
        builder.Entity<Student>().HasIndex(s => s.StudentCode).IsUnique();
        // Mỗi tài khoản gắn tối đa một hồ sơ; xóa tài khoản thì hồ sơ vẫn còn (UserId = null).
        builder.Entity<Student>().HasIndex(s => s.UserId).IsUnique();
        builder.Entity<Student>().HasOne(s => s.User).WithOne(u => u.Student)
            .HasForeignKey<Student>(s => s.UserId).OnDelete(DeleteBehavior.SetNull);
        builder.Entity<Department>().HasIndex(d => d.Code).IsUnique();
        builder.Entity<Cohort>().HasIndex(c => c.Code).IsUnique();
        builder.Entity<ClassRoom>().HasIndex(c => c.ClassCode).IsUnique();
        builder.Entity<Student>().HasOne(s => s.ClassRoom).WithMany(c => c.Students)
            .HasForeignKey(s => s.ClassRoomId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<ClassRoom>().HasOne(c => c.Department).WithMany(d => d.ClassRooms)
            .HasForeignKey(c => c.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<ClassRoom>().HasOne(c => c.Cohort).WithMany(c => c.ClassRooms)
            .HasForeignKey(c => c.CohortId).OnDelete(DeleteBehavior.Restrict);
    }
}
