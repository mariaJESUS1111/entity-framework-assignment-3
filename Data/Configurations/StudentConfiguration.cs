using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineLearningPlatform.Models;

namespace OnlineLearningPlatform.Data.Configurations;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.HasKey(s => s.StudentId);

        builder.Property(s => s.FullName)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(s => s.Email)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(s => s.DateOfBirth)
               .IsRequired();
    }
}
