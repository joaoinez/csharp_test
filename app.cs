#:sdk Microsoft.NET.Sdk

namespace app;

public class App
{
  public static void Syntax()
  {
    Console.WriteLine("Hello, World!");

    // Long - 64-bit integer
    long fooLong = 100000L; // (-9,223,372,036,854,775,808 <= long <= 9,223,372,036,854,775,807)
    ulong fooUlong = 100000L; // (0 <= ulong <= 18,446,744,073,709,551,615)

    // Numbers default to being int or uint depending on size.
    // L is used to denote that this variable value is of type long or ulong

    // Double - Double-precision 64-bit IEEE 754 Floating Point
    double fooDouble = 123.4; // Precision: 15-16 digits

    // Float - Single-precision 32-bit IEEE 754 Floating Point
    float fooFloat = 234.5f; // Precision: 7 digits

    // f is used to denote that this variable value is of type float

    // Decimal - a 128-bits data type, with more precision than other floating-point types,
    // suited for financial and monetary calculations
    decimal fooDecimal = 150.3m;

    string foo;

    foo[1] = "x";

    foo = "Hello";

    DateTime fooDate = DateTime.Now;
    Console.WriteLine(fooDate.ToString("hh:mm, dd MMM yyyy"));

    string path = "C:\\Users\\User\\Desktop";
    string verbatimPath = @"C:\Users\User\Desktop";
    Console.WriteLine(path == verbatimPath); // => true

    // You can split a string over two lines with the @ symbol. To escape " use ""
    string bazString =
      @"Here's some stuff
    on a new line! ""Wow!"", the masses cried";

    const int HoursWorkPerWeek = 9001;
    Console.WriteLine(HoursWorkPerWeek);

    int[] y = [];

    y[0] = 42;

    int[] x = new int[10];

    x[12] = 42;

    // Lists
    // Lists are used more frequently than arrays as they are more flexible
    // The format for declaring a list is
    // List<datatype> <var name> = new List<datatype>();
    List<int> intList = [];
    List<string> stringList = new();
    List<int> z = [9000, 1000, 1337]; // initialize

    // The <> are for generics - Check out the cool stuff section

    Dictionary<int, string> sub = [];

    Dictionary<int, string> dict = new() { { 1, "One" }, { 2, "Two" } };

    // TryParse will default to the type's default value on failure
    // in this case 0
    if (int.TryParse("123", out int tryInt)) // Function is boolean
      Console.WriteLine(tryInt); // 123

    // Convert Integer To String
    // The Convert class has a number of methods to facilitate conversions

    // String to int

    // Better
    bool result = int.TryParse("22", out var integer);
    int.Parse("22");

    // Not recommended
    Convert.ToString(123);

    // Int to string
    tryInt.ToString();

    // Casting
    // Cast decimal 15 to an int
    // and then implicitly cast to long
    long x2 = (int)15M;
  }

  public static void Classes()
  {
    // See Declaration of objects at end of file

    // Use new to instantiate a class
    Bycicle trek = new Bycicle();

    // Call object methods
    // trek.SpeedUp(3); // You should always use setter and getter methods
    trek.Cadence = 100;

    // ToString is a convention to display the value of this Object.
    // Console.WriteLine("trek info: " + trek.Info());

    /* // Instantiate a new Penny Farthing
    PennyFarthing funbike = new PennyFarthing(1, 10);
    Console.WriteLine("funbike info: " + funbike.Info()); */

    Console.Read();
    Test test = new();
    Console.WriteLine(test._foo);
  } // End main method
}

public class Bycicle
{
  /* // Bicycle's Fields/Variables
  public int Cadence // Public: Can be accessed from anywhere
  {
      get // get - define a method to retrieve the property
      { return _cadence; }
      set // set - define a method to set a property
      {
          _cadence = value; // Value is the value passed in to the setter
      }
  }
  private int _cadence; */

  public int Cadence { get; set; }
}

public class Test
{
  private int _foo;

  internal int Wheels // Internal: Accessible from within the assembly
  {
    get;
    private set; // You can set modifiers on the get/set methods
  }
}
