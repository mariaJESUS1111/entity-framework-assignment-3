using Microsoft.EntityFrameworkCore;
using OnlineLearningPlatform.Data;
using OnlineLearningPlatform.Models;

using var context = new LearningPlatformContext();
context.Database.Migrate();

SeedStudentsAndEnrollments(context);

Console.WriteLine("\n=== PART 03: OPERATIONS ===");

// CREATE
AddInstructor(context, "Heba Samir", "heba.samir@learninghub.example.com", "Software testing & QA mentor.");
AddCourse(context, "EF Core Testing & Mocking", "Unit & integration testing data layers.", 69.00m, CourseLevel.Intermediate, isPublished: true, instructorId: 1, categoryId: 5);
AddCourse(context, "Invalid Course", "Missing instructor/category check.", 50.00m, CourseLevel.Beginner, isPublished: false, instructorId: 999, categoryId: 1);
AddSeveralStudents(context);
EnrollStudent(context, studentId: 1, courseId: 4); // Valid published course & not already enrolled
EnrollStudent(context, studentId: 1, courseId: 5); // Refused: unpublished course
EnrollStudent(context, studentId: 1, courseId: 1); // Refused: already enrolled

// READ
FindCourse(context, courseId: 2, title: "ASP.NET Core REST APIs");
FindCourse(context, courseId: 999, title: "Non-Existent Course");
FilterCoursesByPriceRange(context, minPrice: 40m, maxPrice: 120m);
PrintSubCategoriesAndTopLevel(context, parentCategoryId: 1);
PrintCourseRoster(context, courseId: 1);

// UPDATE
ChangeCoursePrice(context, courseId: 1, newPrice: 54.99m);
UpdateEnrollmentProgress(context, studentId: 2, courseId: 1, newProgress: 100, gradeIfCompleted: 95.5m);
UpdateEnrollmentProgress(context, studentId: 2, courseId: 1, newProgress: 150, gradeIfCompleted: null); // Invalid (> 100)
PublishCourse(context, courseId: 5);

// DELETE
UnenrollStudent(context, studentId: 4, courseId: 3);
DeleteCategory(context, categoryId: 1); // Tries removing a category that has sub-categories and catches DbUpdateException
DeleteCategorySafely(context, categoryId: 1); // Safe check refuses deletion
DeleteCourseWithEnrollments(context, courseId: 1);

// BULK OPERATIONS
BulkRaisePublishedCoursePrice(context, CourseLevel.Intermediate, 0.10m);
BulkDeleteDroppedEnrollments(context);

// ---------------------------------------------------------------------------
// PART 02: CODE SEEDING (5+ students, 8+ enrollments across all 3 statuses)
// ---------------------------------------------------------------------------
static void SeedStudentsAndEnrollments(LearningPlatformContext context)
{
    if (!context.Students.Any())
    {
        var students = new List<Student>
        {
            new() { FullName = "Youssef Adel", Email = "youssef.adel@student.example.com", DateOfBirth = new DateTime(2001, 4, 12) },
            new() { FullName = "Mariam Nabil", Email = "mariam.nabil@student.example.com", DateOfBirth = new DateTime(2000, 9, 25) },
            new() { FullName = "Ziad Kamal", Email = "ziad.kamal@student.example.com", DateOfBirth = new DateTime(2002, 1, 8) },
            new() { FullName = "Salma Sherif", Email = "salma.sherif@student.example.com", DateOfBirth = new DateTime(1999, 11, 30) },
            new() { FullName = "Mostafa Hany", Email = "mostafa.hany@student.example.com", DateOfBirth = new DateTime(2003, 7, 19) }
        };

        context.Students.AddRange(students);
        context.SaveChanges();
        Console.WriteLine($"Seeded {students.Count} students.");
    }

    if (!context.Enrollments.Any())
    {
        var enrollments = new List<Enrollment>
        {
            new() { StudentId = 1, CourseId = 1, EnrolledDate = DateTime.UtcNow.AddDays(-30), ProgressPercentage = 100, Status = EnrollmentStatus.Completed, FinalGrade = 92.0m },
            new() { StudentId = 1, CourseId = 2, EnrolledDate = DateTime.UtcNow.AddDays(-20), ProgressPercentage = 55, Status = EnrollmentStatus.Active, FinalGrade = null },
            new() { StudentId = 2, CourseId = 1, EnrolledDate = DateTime.UtcNow.AddDays(-25), ProgressPercentage = 75, Status = EnrollmentStatus.Active, FinalGrade = null },
            new() { StudentId = 2, CourseId = 3, EnrolledDate = DateTime.UtcNow.AddDays(-40), ProgressPercentage = 100, Status = EnrollmentStatus.Completed, FinalGrade = 88.5m },
            new() { StudentId = 3, CourseId = 1, EnrolledDate = DateTime.UtcNow.AddDays(-15), ProgressPercentage = 20, Status = EnrollmentStatus.Dropped, FinalGrade = null },
            new() { StudentId = 3, CourseId = 2, EnrolledDate = DateTime.UtcNow.AddDays(-10), ProgressPercentage = 40, Status = EnrollmentStatus.Active, FinalGrade = null },
            new() { StudentId = 4, CourseId = 3, EnrolledDate = DateTime.UtcNow.AddDays(-18), ProgressPercentage = 10, Status = EnrollmentStatus.Dropped, FinalGrade = null },
            new() { StudentId = 5, CourseId = 4, EnrolledDate = DateTime.UtcNow.AddDays(-12), ProgressPercentage = 100, Status = EnrollmentStatus.Completed, FinalGrade = 96.0m },
            new() { StudentId = 5, CourseId = 2, EnrolledDate = DateTime.UtcNow.AddDays(-8), ProgressPercentage = 15, Status = EnrollmentStatus.Dropped, FinalGrade = null }
        };

        context.Enrollments.AddRange(enrollments);
        context.SaveChanges();
        Console.WriteLine($"Seeded {enrollments.Count} enrollments.");
    }
}

// ---------------------------------------------------------------------------
// CREATE OPERATIONS
// ---------------------------------------------------------------------------
static void AddInstructor(LearningPlatformContext context, string fullName, string email, string? bio)
{
    var instructor = new Instructor
    {
        FullName = fullName,
        Email = email,
        Bio = bio,
        JoinedDate = DateTime.UtcNow
    };

    context.Instructors.Add(instructor);
    context.SaveChanges();
    Console.WriteLine($"[AddInstructor] Added '{instructor.FullName}' with Id = {instructor.InstructorId}.");
}

static void AddCourse(
    LearningPlatformContext context,
    string title,
    string? description,
    decimal price,
    CourseLevel level,
    bool isPublished,
    int instructorId,
    int categoryId)
{
    bool instructorExists = context.Instructors.Any(i => i.InstructorId == instructorId);
    bool categoryExists = context.Categories.Any(c => c.CategoryId == categoryId);

    if (!instructorExists || !categoryExists)
    {
        Console.WriteLine($"[AddCourse] Cannot add '{title}': InstructorId={instructorId} exists={instructorExists}, CategoryId={categoryId} exists={categoryExists}.");
        return;
    }

    var course = new Course
    {
        Title = title,
        Description = description,
        Price = price,
        Level = level,
        IsPublished = isPublished,
        PublishedDate = isPublished ? DateTime.UtcNow : null,
        InstructorId = instructorId,
        CategoryId = categoryId
    };

    context.Courses.Add(course);
    context.SaveChanges();
    Console.WriteLine($"[AddCourse] Added '{course.Title}' (Id = {course.CourseId}).");
}

static void AddSeveralStudents(LearningPlatformContext context)
{
    var batch = new List<Student>
    {
        new() { FullName = "Dina Magdy", Email = "dina.magdy@student.example.com", DateOfBirth = new DateTime(2001, 2, 14) },
        new() { FullName = "Kareem Wael", Email = "kareem.wael@student.example.com", DateOfBirth = new DateTime(2000, 8, 22) },
        new() { FullName = "Rana Tamer", Email = "rana.tamer@student.example.com", DateOfBirth = new DateTime(2002, 5, 3) }
    };

    context.Students.AddRange(batch);
    context.SaveChanges();

    var ids = string.Join(", ", batch.Select(s => s.StudentId));
    Console.WriteLine($"[AddSeveralStudents] Inserted {batch.Count} students. Generated Ids: {ids}.");
}

static void EnrollStudent(LearningPlatformContext context, int studentId, int courseId)
{
    var student = context.Students.Find(studentId);
    if (student is null)
    {
        Console.WriteLine($"[EnrollStudent] Refused: Student {studentId} does not exist.");
        return;
    }

    var course = context.Courses.Find(courseId);
    if (course is null)
    {
        Console.WriteLine($"[EnrollStudent] Refused: Course {courseId} does not exist.");
        return;
    }

    if (!course.IsPublished)
    {
        Console.WriteLine($"[EnrollStudent] Refused: Course '{course.Title}' (Id={courseId}) is not published.");
        return;
    }

    bool alreadyEnrolled = context.Enrollments.Any(e => e.StudentId == studentId && e.CourseId == courseId);
    if (alreadyEnrolled)
    {
        Console.WriteLine($"[EnrollStudent] Refused: Student '{student.FullName}' is already enrolled in '{course.Title}'.");
        return;
    }

    context.Enrollments.Add(new Enrollment
    {
        StudentId = studentId,
        CourseId = courseId,
        EnrolledDate = DateTime.UtcNow,
        ProgressPercentage = 0,
        Status = EnrollmentStatus.Active,
        FinalGrade = null
    });
    context.SaveChanges();
    Console.WriteLine($"[EnrollStudent] Enrolled '{student.FullName}' in '{course.Title}'.");
}

// ---------------------------------------------------------------------------
// READ OPERATIONS
// ---------------------------------------------------------------------------
static void FindCourse(LearningPlatformContext context, int courseId, string title)
{
    var byId = context.Courses.Find(courseId);
    Console.WriteLine(byId is null
        ? $"[FindCourse by Id={courseId}] not found"
        : $"[FindCourse by Id={courseId}] Found: '{byId.Title}' (${byId.Price}, {byId.Level})");

    var byTitle = context.Courses.FirstOrDefault(c => c.Title == title);
    Console.WriteLine(byTitle is null
        ? $"[FindCourse by Title='{title}'] not found"
        : $"[FindCourse by Title='{title}'] Found: Id={byTitle.CourseId}, ${byTitle.Price}, {byTitle.Level}");
}

static void FilterCoursesByPriceRange(LearningPlatformContext context, decimal minPrice, decimal maxPrice)
{
    var courses = context.Courses
        .Where(c => c.Price >= minPrice && c.Price <= maxPrice)
        .OrderByDescending(c => c.Price)
        .Select(c => new { c.Title, c.Level, c.Price })
        .ToList();

    Console.WriteLine($"[FilterCourses] Courses priced between ${minPrice} and ${maxPrice} (desc):");
    foreach (var item in courses)
    {
        Console.WriteLine($"  - {item.Title} | {item.Level} | ${item.Price}");
    }
}

static void PrintSubCategoriesAndTopLevel(LearningPlatformContext context, int parentCategoryId)
{
    var directSubCategories = context.Categories
        .Where(c => c.ParentCategoryId == parentCategoryId)
        .ToList();

    Console.WriteLine($"[SubCategories] Direct sub-categories of CategoryId={parentCategoryId}:");
    if (directSubCategories.Count == 0)
    {
        Console.WriteLine("  - None found.");
    }
    else
    {
        foreach (var sub in directSubCategories)
        {
            Console.WriteLine($"  - [{sub.CategoryId}] {sub.Name}");
        }
    }

    var topLevel = context.Categories
        .Where(c => c.ParentCategoryId == null)
        .ToList();

    Console.WriteLine("[SubCategories] Top-level categories:");
    foreach (var top in topLevel)
    {
        Console.WriteLine($"  - [{top.CategoryId}] {top.Name}");
    }
}

static void PrintCourseRoster(LearningPlatformContext context, int courseId)
{
    var course = context.Courses.Find(courseId);
    if (course is null)
    {
        Console.WriteLine($"[CourseRoster] Course {courseId} not found.");
        return;
    }

    var studentIds = context.Enrollments
        .Where(e => e.CourseId == courseId)
        .Select(e => e.StudentId)
        .ToList();

    var studentNames = context.Students
        .Where(s => studentIds.Contains(s.StudentId))
        .Select(s => s.FullName)
        .ToList();

    Console.WriteLine($"[CourseRoster] '{course.Title}' has {studentNames.Count} enrolled student(s): {string.Join(", ", studentNames)}");
}

// ---------------------------------------------------------------------------
// UPDATE OPERATIONS
// ---------------------------------------------------------------------------
static void ChangeCoursePrice(LearningPlatformContext context, int courseId, decimal newPrice)
{
    var course = context.Courses.Find(courseId);
    if (course is null)
    {
        Console.WriteLine($"[ChangePrice] Course {courseId} not found.");
        return;
    }

    decimal oldPrice = course.Price;
    course.Price = newPrice;
    context.SaveChanges();
    Console.WriteLine($"[ChangePrice] '{course.Title}' price updated from ${oldPrice} to ${course.Price}.");
}

static void UpdateEnrollmentProgress(
    LearningPlatformContext context,
    int studentId,
    int courseId,
    int newProgress,
    decimal? gradeIfCompleted)
{
    if (newProgress < 0 || newProgress > 100)
    {
        Console.WriteLine($"[UpdateProgress] Rejected progress {newProgress}: must be between 0 and 100.");
        return;
    }

    var enrollment = context.Enrollments.Find(studentId, courseId);
    if (enrollment is null)
    {
        Console.WriteLine($"[UpdateProgress] Enrollment not found for Student={studentId}, Course={courseId}.");
        return;
    }

    enrollment.ProgressPercentage = newProgress;
    if (newProgress == 100)
    {
        enrollment.Status = EnrollmentStatus.Completed;
        enrollment.FinalGrade = gradeIfCompleted ?? 100m;
    }

    context.SaveChanges();
    Console.WriteLine($"[UpdateProgress] Student={studentId}, Course={courseId} -> Progress={enrollment.ProgressPercentage}%, Status={enrollment.Status}, Grade={enrollment.FinalGrade?.ToString() ?? "N/A"}.");
}

static void PublishCourse(LearningPlatformContext context, int courseId)
{
    var course = context.Courses.Find(courseId);
    if (course is null)
    {
        Console.WriteLine($"[PublishCourse] Course {courseId} not found.");
        return;
    }

    course.IsPublished = true;
    course.PublishedDate ??= DateTime.UtcNow;
    context.SaveChanges();
    Console.WriteLine($"[PublishCourse] Published '{course.Title}' on {course.PublishedDate:yyyy-MM-dd}.");
}

// ---------------------------------------------------------------------------
// DELETE OPERATIONS
// ---------------------------------------------------------------------------
static void UnenrollStudent(LearningPlatformContext context, int studentId, int courseId)
{
    var enrollment = context.Enrollments.Find(studentId, courseId);
    if (enrollment is null)
    {
        Console.WriteLine($"[Unenroll] Enrollment not found for Student={studentId}, Course={courseId}.");
        return;
    }

    context.Enrollments.Remove(enrollment);
    context.SaveChanges();
    Console.WriteLine($"[Unenroll] Removed Student={studentId} from Course={courseId}.");
}

static void DeleteCategory(LearningPlatformContext context, int categoryId)
{
    var category = context.Categories.Find(categoryId);
    if (category is null)
    {
        Console.WriteLine($"[DeleteCategory] Category {categoryId} not found.");
        return;
    }

    try
    {
        context.Categories.Remove(category);
        context.SaveChanges();
        Console.WriteLine($"[DeleteCategory] Deleted category '{category.Name}'.");
    }
    catch (DbUpdateException ex)
    {
        context.ChangeTracker.Clear();
        Console.WriteLine($"[DeleteCategory] DbUpdateException while deleting '{category.Name}': {ex.Message}");
    }
}

static void DeleteCategorySafely(LearningPlatformContext context, int categoryId)
{
    var category = context.Categories.Find(categoryId);
    if (category is null)
    {
        Console.WriteLine($"[DeleteCategorySafely] Category {categoryId} not found.");
        return;
    }

    bool hasSubCategories = context.Categories.Any(c => c.ParentCategoryId == categoryId);
    if (hasSubCategories)
    {
        Console.WriteLine($"[DeleteCategorySafely] Cannot delete '{category.Name}' because it still has sub-categories.");
        return;
    }

    context.Categories.Remove(category);
    context.SaveChanges();
    Console.WriteLine($"[DeleteCategorySafely] Safely deleted '{category.Name}'.");
}

static void DeleteCourseWithEnrollments(LearningPlatformContext context, int courseId)
{
    var course = context.Courses.Find(courseId);
    if (course is null)
    {
        Console.WriteLine($"[DeleteCourse] Course {courseId} not found.");
        return;
    }

    int beforeCount = context.Enrollments.Count(e => e.CourseId == courseId);
    Console.WriteLine($"[DeleteCourse] Enrollments for '{course.Title}' before delete: {beforeCount}");

    context.Courses.Remove(course);
    context.SaveChanges();

    // EnrollmentConfiguration configured DeleteBehavior.Cascade on Course -> Enrollments,
    // so deleting the principal Course automatically deletes its dependent Enrollment rows.
    int afterCount = context.Enrollments.Count(e => e.CourseId == courseId);
    Console.WriteLine($"[DeleteCourse] Enrollments for '{course.Title}' after delete: {afterCount}");
}

// ---------------------------------------------------------------------------
// BULK OPERATIONS
// ---------------------------------------------------------------------------
static void BulkRaisePublishedCoursePrice(LearningPlatformContext context, CourseLevel level, decimal percentageRaise)
{
    int affected = context.Courses
        .Where(c => c.IsPublished && c.Level == level)
        .ExecuteUpdate(setters => setters.SetProperty(
            c => c.Price,
            c => c.Price * (1 + percentageRaise)));

    Console.WriteLine($"[BulkPriceRaise] Raised {level} published courses by {percentageRaise:P0}. Affected rows: {affected}");
}

static void BulkDeleteDroppedEnrollments(LearningPlatformContext context)
{
    int affected = context.Enrollments
        .Where(e => e.Status == EnrollmentStatus.Dropped)
        .ExecuteDelete();

    Console.WriteLine($"[BulkDelete] Deleted Dropped enrollments. Affected rows: {affected}");
}
