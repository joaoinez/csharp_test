#:sdk Microsoft.NET.Sdk

namespace MiscStuff;

// Interfaces only contain signatures of the members, without the implementation.
interface IJumpable
{
  void Jump(int meters); // all interface members are implicitly public
}

interface IBreakable
{
  bool Broken { get; } // interfaces can contain properties as well as methods & events
}

// Classes can inherit only one other class, but can implement any amount of interfaces,
// however the base class name must be the first in the list and all interfaces follow
class MountainBike : IJumpable, IBreakable
{
  int damage = 0;

  public void Jump(int meters)
  {
    damage += meters;
  }

  /* public bool Broken
  {
    get { return damage > 100; }
  } */
  public bool Broken => damage > 100;
}

public static class PragmaWarning
{
  // Obsolete attribute
  [Obsolete("Use NewMethod instead", false)]
  public static void ObsoleteMethod()
  {
    // obsolete code
  }

  public static void NewMethod()
  {
    // new code
  }

  public static void Main()
  {
    ObsoleteMethod(); // CS0618: 'ObsoleteMethod is obsolete: Use NewMethod instead'
#pragma warning disable CS0618
    ObsoleteMethod(); // no warning
#pragma warning restore CS0618
    ObsoleteMethod(); // CS0618: 'ObsoleteMethod is obsolete: Use NewMethod instead'
  }
}

// PATTERN MATCHING
class PatternMatchingTest
{
  public static (string, int)? CreateLogMessage(object data)
  {
    switch (data)
    {
      // Additional filtering using when
      case System.Net.Http.HttpRequestException h when h.Message.Contains("404"):
        return (h.Message, 404);
      case System.Net.Http.HttpRequestException h when h.Message.Contains("400"):
        return (h.Message, 400);
      case Exception e:
        return (e.Message, 500);
      case string s:
        return (s, s.Contains("Error") ? 500 : 200);
      case null:
        return null;
      default:
        return (data.ToString(), 500);
    }
  }
}

// REFERENCE LOCALS
// Allow you to return a reference to an object instead of just its value
class RefLocalsTest
{
  // note ref in return
  public static ref string FindItem(string[] arr, string el)
  {
    for (int i = 0; i < arr.Length; i++)
    {
      if (arr[i] == el)
      {
        // return the reference
        return ref arr[i];
      }
    }
    throw new Exception("Item not found");
  }

  public static void SomeMethod()
  {
    string[] arr = { "this", "is", "an", "array" };

    // note refs everywhere
    ref string item = ref FindItem(arr, "array");
    item = "apple";
    Console.WriteLine(arr[3]); // => apple
  }
}
