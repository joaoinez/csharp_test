#:sdk Microsoft.NET.Sdk

namespace test;

public class Test
{
  /* public static void Main()
  {
      Dictionary<int, int> numMap = [];
      List<int> z = new List<int> { 9000, 1000, 1337 };
  }

  public class InnerClass
  {
      public int _foo = 42;
  }

  record ARecord(string Csharp); */

  /* public static int MethodSignatures(
      int maxCount, // First variable, expects an int
      int count = 0, // will default the value to 0 if not passed in
      int another = 3,
      params string[] otherParams // captures all other parameters passed to method
  )
  {
      return -1;
  } */

  public static void MethodSignatures(ref int maxCount, out int count)
  {
    maxCount = 10;
    count = 15;
  }

  public static void Caller()
  {
    var someInt = 5;
    var count = 4;
    MethodSignatures(ref someInt, out count);
    Console.WriteLine(count);
  }
}

class ReferenceTypeExample
{
  static void Enroll(out Student student)
  {
    //We need to initialize the variable in the method before we can do anything
    student = new() { Enrolled = false };
  }
}

public class Student
{
  public string Name { get; set; }
  public bool Enrolled { get; set; }

  // GENERICS
  // The classes for TKey and TValue is specified by the user calling this function.
  // This method emulates Python's dict.setdefault()
  public static TValue SetDefault<TKey, TValue>(
    IDictionary<TKey, TValue> dictionary,
    TKey key,
    TValue defaultItem
  )
  {
    if (!dictionary.TryGetValue(key, out TValue result))
      return dictionary[key] = defaultItem;
    return result;
  }

  // You can narrow down the objects that are passed in
  public static void IterateAndPrint<T>(T toPrint)
    where T : IEnumerable<int>
  {
    // We can iterate, since T is a IEnumerable
    foreach (var item in toPrint)
      // Item is an int
      Console.WriteLine(item.ToString());
  }

  // YIELD
  // Usage of the "yield" keyword indicates that the method it appears in is an Iterator
  // (this means you can use it in a foreach loop)
  public static IEnumerable<int> YieldCounter(int limit = 10)
  {
    for (var i = 0; i < limit; i++)
      yield return i;
  }

  // which you would call like this :
  public static void PrintYieldCounterToConsole()
  {
    foreach (var counter in YieldCounter())
      Console.WriteLine(counter);
  }

  // you can use more than one "yield return" in a method
  public static IEnumerable<int> ManyYieldCounter()
  {
    yield return 0;
    yield return 1;
    yield return 2;
    yield return 3;
  }

  public static void Main()
  {
    foreach (var item in ManyYieldCounter())
    {
      Console.WriteLine(item);
    }

    int? nullable = null; // short hand for Nullable<int>
    Console.WriteLine("Nullable variable: " + nullable);
    bool hasValue = nullable.HasValue; // true if not null

    var magic = "Hello";

    Func<int, int> square = (x) => x * x; // Last T item is the return value

    string some = "";
    if (true)
      some = null;
  }
}
