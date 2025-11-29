#:sdk Microsoft.NET.Sdk

namespace FileTest;

public class FileTest
{
  public static void Main()
  {
    // DISPOSABLE RESOURCES MANAGEMENT - let you handle unmanaged resources easily.
    // Most of objects that access unmanaged resources (file handle, device contexts, etc.)
    // implement the IDisposable interface. The using statement takes care of
    // cleaning those IDisposable objects for you.
    using (StreamWriter writer = new StreamWriter("log.txt"))
    {
      writer.WriteLine("Nothing suspicious here");
      // At the end of scope, resources will be released.
      // Even if an exception is thrown.
    }
  }

  // PARALLEL FRAMEWORK
  // https://devblogs.microsoft.com/csharpfaq/parallel-programming-in-net-framework-4-getting-started/
}
