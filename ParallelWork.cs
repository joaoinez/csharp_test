#:sdk Microsoft.NET.Sdk

namespace ParallelWork;

public class ParallelWork
{
  // PARALLEL FRAMEWORK
  // https://devblogs.microsoft.com/csharpfaq/parallel-programming-in-net-framework-4-getting-started/

  public static void Main()
  {
    var words = new List<string> { "dog", "cat", "horse", "pony" };

    Parallel.ForEach(
      words,
      new ParallelOptions() { MaxDegreeOfParallelism = 4 },
      word => Console.WriteLine(word)
    );
  }
}
