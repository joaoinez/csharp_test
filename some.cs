#:sdk Microsoft.NET.Sdk

using System.Dynamic;

namespace some;

public class Some
{
  public static void Main()
  {
    string foo;

    foo = "Hello, World!";

    Console.WriteLine(foo);

    // DYNAMIC OBJECTS (great for working with other languages)
    dynamic student = new ExpandoObject();
    student.FirstName = "First Name"; // No need to define class first!

    // You can even add methods (returns a string, and takes in a string)
    student.Introduce = new Func<string, string>(
      (introduceTo) => string.Format("Hey {0}, this is {1}", student.FirstName, introduceTo)
    );
    Console.WriteLine(student.Introduce("Beth"));
  }
}
