#:sdk Microsoft.NET.Sdk

namespace StaticThings;

class Student
{
  public static int TotalStudents { get; private set; } // static property

  public string Name { get; set; }

  public Student(string name)
  {
    Name = name;
    TotalStudents++; // increments whenever a new object is created
  }
}

// Example: Instance member that tracks enrollment date per student
class Course
{
  public string CourseName { get; set; }
  public DateTime EnrollmentDate { get; set; } // Instance member - unique per Course object

  public Course(string courseName)
  {
    CourseName = courseName;
    EnrollmentDate = DateTime.Now; // Each instance gets its own enrollment date
  }
}

class StaticThings
{
  static void Main()
  {
    Console.WriteLine("=== Static vs Instance Members Example ===\n");

    // Static member example
    Student s1 = new("Alex");
    Student s2 = new("Maria");
    Console.WriteLine("Total Students: " + Student.TotalStudents);

    // Instance member example
    Course c1 = new("Math");
    System.Threading.Thread.Sleep(100); // Small delay
    Course c2 = new("Science");

    Console.WriteLine(
      $"\n{c1.CourseName} enrollment: {c1.EnrollmentDate.ToString("HH:mm:ss.fff")}"
    );
    Console.WriteLine($"{c2.CourseName} enrollment: {c2.EnrollmentDate.ToString("HH:mm:ss.fff")}");

    // Demonstrating memory management
    Console.WriteLine("\n=== Memory Management Demo ===");
    c1 = null; // c1's Course object becomes eligible for garbage collection
    Console.WriteLine("c1 set to null - its Course object is now eligible for GC");
    Console.WriteLine($"But TotalStudents still exists: {Student.TotalStudents}");

    // Force garbage collection (normally you shouldn't do this)
    GC.Collect();
    GC.WaitForPendingFinalizers();
    Console.WriteLine("Garbage collection completed - c1's Course object may be reclaimed");
    Console.WriteLine($"TotalStudents still in memory: {Student.TotalStudents}");
  }
}