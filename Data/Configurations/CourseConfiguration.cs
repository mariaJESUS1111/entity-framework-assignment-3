using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineLearningPlatform.Models;

namespace OnlineLearningPlatform.Data.Configurations;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.HasKey(c => c.CourseId);

        builder.Property(c => c.Title)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(c => c.Description)
               .HasMaxLength(2000);

        builder.Property(c => c.Price)
               .IsRequired()
               .HasPrecision(10, 2);

        builder.Property(c => c.Level)
               .IsRequired();

        builder.Property(c => c.IsPublished)
               .IsRequired();

        builder.Property(c => c.PublishedDate)
               .IsRequired(false);

        builder.HasOne(c => c.Instructor)
               .WithMany(i => i.Courses)
               .HasForeignKey(c => c.InstructorId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.Category)
               .WithMany(cat => cat.Courses)
               .HasForeignKey(c => c.CategoryId)
               .OnDelete(DeleteBehavior.Restrict);

        // 6 courses: mix of published/unpublished across instructors, categories, and levels
        builder.HasData(
            new Course
            {
                CourseId = 1,
                Title = "C# Fundamentals for Beginners",
                Description = "Variables, OOP, collections, and LINQ basics.",
                Price = 49.99m,
                Level = CourseLevel.Beginner,
                IsPublished = true,
                PublishedDate = new DateTime(2025, 2, 1, 0, 0, 0, DateTimeKind.Utc),
                InstructorId = 1,
                CategoryId = 1
            },
            new Course
            {
                CourseId = 2,
                Title = "ASP.NET Core REST APIs",
                Description = "Building production Web APIs with .NET.",
                Price = 89.00m,
                Level = CourseLevel.Intermediate,
                IsPublished = true,
                PublishedDate = new DateTime(2025, 3, 15, 0, 0, 0, DateTimeKind.Utc),
                InstructorId = 2,
                CategoryId = 5
            },
            new Course
            {
                CourseId = 3,
                Title = "EF Core Deep Dive",
                Description = "Change tracking, relationships, migrations, and bulk ops.",
                Price = 119.50m,
                Level = CourseLevel.Advanced,
                IsPublished = true,
                PublishedDate = new DateTime(2025, 5, 10, 0, 0, 0, DateTimeKind.Utc),
                InstructorId = 1,
                CategoryId = 5
            },
            new Course
            {
                CourseId = 4,
                Title = "SQL Server Query Tuning",
                Description = "Execution plans, indexes, and query optimization.",
                Price = 99.00m,
                Level = CourseLevel.Advanced,
                IsPublished = true,
                PublishedDate = new DateTime(2025, 6, 20, 0, 0, 0, DateTimeKind.Utc),
                InstructorId = 3,
                CategoryId = 4
            },
            new Course
            {
                CourseId = 5,
                Title = "Backend Architecture & Microservices",
                Description = "Distributed systems patterns and messaging.",
                Price = 149.00m,
                Level = CourseLevel.Advanced,
                IsPublished = false,
                PublishedDate = null,
                InstructorId = 2,
                CategoryId = 3
            },
            new Course
            {
                CourseId = 6,
                Title = "Intro to Relational Databases",
                Description = "Tables, keys, joins, and normalization from scratch.",
                Price = 39.00m,
                Level = CourseLevel.Beginner,
                IsPublished = false,
                PublishedDate = null,
                InstructorId = 3,
                CategoryId = 2
            }
        );
    }
}
