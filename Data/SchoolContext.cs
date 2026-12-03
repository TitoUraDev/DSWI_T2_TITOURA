using DSWI_T2_TITOURA.Models;
using Microsoft.EntityFrameworkCore;
namespace DSWI_T2_TITOURA.Data;
public partial class SchoolContext(DbContextOptions<SchoolContext> options) : DbContext(options) {
 public virtual DbSet<Student> Students {get;set;}
 public virtual DbSet<Course> Courses {get;set;}
 public virtual DbSet<StudentCourse> StudentCourses {get;set;}
 protected override void OnModelCreating(ModelBuilder b) {
 b.Entity<Student>(e=>{e.ToTable("Students");e.HasKey(x=>x.Id);e.Property(x=>x.Name).HasMaxLength(100).IsRequired();e.Property(x=>x.Email).HasMaxLength(100).IsRequired();e.HasIndex(x=>x.Email).IsUnique();e.Property(x=>x.DateOfBirth).HasColumnType("date");});
 b.Entity<Course>(e=>{e.ToTable("Courses");e.HasKey(x=>x.Id);e.Property(x=>x.Name).HasMaxLength(100).IsRequired();e.Property(x=>x.Description).HasMaxLength(255);});
 b.Entity<StudentCourse>(e=>{e.ToTable("StudentCourses");e.HasKey(x=>x.Id);e.HasOne(x=>x.Student).WithMany(x=>x.StudentCourses).HasForeignKey(x=>x.StudentId).OnDelete(DeleteBehavior.Cascade);e.HasOne(x=>x.Course).WithMany(x=>x.StudentCourses).HasForeignKey(x=>x.CourseId).OnDelete(DeleteBehavior.Cascade);});
 }
}
