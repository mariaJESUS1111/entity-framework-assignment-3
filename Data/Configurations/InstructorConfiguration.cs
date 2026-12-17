using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineLearningPlatform.Models;

namespace OnlineLearningPlatform.Data.Configurations;

public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
{
    public void Configure(EntityTypeBuilder<Instructor> builder)
    {
        builder.HasKey(i => i.InstructorId);

        builder.Property(i => i.FullName)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(i => i.Email)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(i => i.Bio)
               .HasMaxLength(1000);

        builder.Property(i => i.JoinedDate)
               .IsRequired();

        builder.HasMany(i => i.Courses)
               .WithOne(c => c.Instructor)
               .HasForeignKey(c => c.InstructorId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Instructor
            {
                InstructorId = 1,
                FullName = "Tarek Mansour",
                Email = "tarek.mansour@learninghub.example.com",
                Bio = "Backend & cloud architect specializing in .NET and SQL Server.",
                JoinedDate = new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Utc)
            },
            new Instructor
            {
                InstructorId = 2,
                FullName = "Nadia El-Sayed",
                Email = "nadia.elsayed@learninghub.example.com",
                Bio = "Full-stack educator focusing on clean architecture and APIs.",
                JoinedDate = new DateTime(2024, 3, 10, 0, 0, 0, DateTimeKind.Utc)
            },
            new Instructor
            {
                InstructorId = 3,
                FullName = "Karim Hassan",
                Email = "karim.hassan@learninghub.example.com",
                Bio = "Data engineer and performance tuning specialist.",
                JoinedDate = new DateTime(2024, 6, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
