using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineLearningPlatform.Models;

namespace OnlineLearningPlatform.Data.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.CategoryId);

        builder.Property(c => c.Name)
               .IsRequired()
               .HasMaxLength(120);

        builder.Property(c => c.Description)
               .HasMaxLength(500);

        // Self-referencing tree: prevent deleting a parent category that still has sub-categories
        builder.HasOne(c => c.ParentCategory)
               .WithMany(c => c.SubCategories)
               .HasForeignKey(c => c.ParentCategoryId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.Courses)
               .WithOne(co => co.Category)
               .HasForeignKey(co => co.CategoryId)
               .OnDelete(DeleteBehavior.Restrict);

        // 5 categories forming 3 levels:
        // Level 1: Programming (1), Databases (2)
        // Level 2: Backend (3 -> 1), Relational DB (4 -> 2)
        // Level 3: ASP.NET Core (5 -> 3)
        builder.HasData(
            new Category
            {
                CategoryId = 1,
                Name = "Programming",
                Description = "Core programming concepts and software engineering",
                ParentCategoryId = null
            },
            new Category
            {
                CategoryId = 2,
                Name = "Databases",
                Description = "Database design, querying, and storage systems",
                ParentCategoryId = null
            },
            new Category
            {
                CategoryId = 3,
                Name = "Backend",
                Description = "Server-side applications, APIs, and services",
                ParentCategoryId = 1
            },
            new Category
            {
                CategoryId = 4,
                Name = "Relational DB",
                Description = "SQL, indexing, normalization, and transactions",
                ParentCategoryId = 2
            },
            new Category
            {
                CategoryId = 5,
                Name = "ASP.NET Core",
                Description = "Web APIs, MVC, and EF Core with .NET",
                ParentCategoryId = 3
            }
        );
    }
}
