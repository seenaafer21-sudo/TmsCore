// ============================================================
// Program.cs — TMS Core Lab: Session 1 (The Data Model)
// ============================================================

Console.WriteLine("========== Exercise 1: Null Safety ==========");

// Null-conditional operator '?.' — skip the call if null
string? region = null;
string? upperRegion = region?.ToUpper();
Console.WriteLine($"Region (conditional): {upperRegion}");

// Null-coalescing operator '??' — provide a fallback value
string displayRegion = region ?? "Unassigned";
Console.WriteLine($"Region (coalesced): {displayRegion}");

// Null-coalescing assignment '??=' — assign only if currently null
region ??= "Addis Ababa";
Console.WriteLine($"Region (assigned): {region}");

// First TMS variables
string studentName = "Abeba";
string studentId = "STU-001";
int enrollmentCount = 3;
decimal grantAmount = 1999.99m;
DateTime enrolledAt = DateTime.UtcNow;
string? campusRegion = null;

Console.WriteLine($"Student: {studentName} ({studentId})");
Console.WriteLine($"Courses: {enrollmentCount}");
Console.WriteLine($"Grant: {grantAmount:F2}");
Console.WriteLine($"Enrolled: {enrolledAt:yyyy-MM-dd}");
Console.WriteLine($"Campus: {campusRegion ?? "Not assigned"}");

Console.WriteLine();
Console.WriteLine("========== Exercise 2: Primitives (decimal vs double) ==========");

// Legacy (buggy) implementation — kept only to show the drift
double grantPerStudentLegacy = 1999.99;
double totalAllocationLegacy = grantPerStudentLegacy * 100_000;
Console.WriteLine($"Total allocated (double):  {totalAllocationLegacy}");

// Fixed implementation — exact financial math
decimal grantPerStudent = 1999.99m;
decimal totalAllocation = grantPerStudent * 100_000m;
Console.WriteLine($"Total allocated (decimal): {totalAllocation}");
Console.WriteLine($"Total allocated (formatted): {totalAllocation:F2}");

Console.WriteLine();
Console.WriteLine("========== Exercise 3: Immutable EnrollmentRecord ==========");

var enrollment = new EnrollmentRecord("STU-001", "CS-401", DateTime.UtcNow);
Console.WriteLine(enrollment);

// enrollment.CourseCode = "HACKED"; // Uncomment to see the compiler error (init-only)

// Non-destructive copy — creates a NEW record with one field changed
var corrected = enrollment with { CourseCode = "CS-402" };
Console.WriteLine(corrected);

// Value equality — two records with the same data are equal
var duplicate = new EnrollmentRecord("STU-001", "CS-401", enrollment.EnrolledAt);
Console.WriteLine($"Same data? {enrollment == duplicate}");

Console.WriteLine();
Console.WriteLine("========== Exercise 3 Part 2: Course validation ==========");

var course = new Course { Code = "CS-401", Title = "Advanced C#", Capacity = 30 };
Console.WriteLine($"Course: {course.Title} (Capacity: {course.Capacity})");

try
{
    course.Capacity = -5;
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}

try
{
    course.Title = "";
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}

Console.WriteLine();
Console.WriteLine("========== Exercise 3 Part 3: Student validation ==========");

var s = new Student { Id = "S1", Name = "Abeba", Age = 20, GPA = 3.8m };
Console.WriteLine($"Student: {s.Name}, GPA: {s.GPA}");

// Uncomment any of these to see the corresponding exception:
// new Student { Id = "S2", Name = "", Age = 20, GPA = 3.0m };
// new Student { Id = "S3", Name = "Test", Age = 12, GPA = 3.0m };
// new Student { Id = "S4", Name = "Test", Age = 20, GPA = 5.0m };

Console.WriteLine();
Console.WriteLine("========== Exercise 3B: Polymorphic Grade Report ==========");

PrintGradeReport(new IGradable[]
{
    new Quiz { Title = "C# Basics", CorrectAnswers = 18, TotalQuestions = 20 },
    new LabAssignment { Title = "Registration API", FunctionalityScore = 90m, CodeQualityScore = 85m }
});

// Local function: processes any type implementing IGradable, without knowing
// the concrete type (Quiz, LabAssignment, or anything added later).
void PrintGradeReport(IEnumerable<IGradable> assessments)
{
    Console.WriteLine("--- Grade Report ---");
    foreach (var item in assessments)
    {
        Console.WriteLine($"{item.Title}: {item.CalculateGrade():F2}%");
    }
}