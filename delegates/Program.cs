using System;

//public class Program
//{
//    public delegate int MathOperation(int a, int b);
//    public static void Main()
//    {
//        static int Add(int a, int b) => a + b;
//        static int Subtract(int a, int b) => a - b;

//        MathOperation addOperation = Add;
//        MathOperation subtractOperation = Subtract;

//        int sum = addOperation(5, 3);
//        int sub = subtractOperation(5, 3);

//        //Console.WriteLine($"Sum: {sum}, Sub: {sub}");

//        //Func<> Example

//        Func<int, int, int> multiply = (x, y) => x * y;
//        Func<int, int, string> Addition = (x, y) =>
//        {
//            int result = x + y;
//            return $"Addition is: {result}";
//        };
//        //Console.WriteLine($"Multiply: {Addition(4,5)}");

//        Action message = () => Console.WriteLine("Hello");
//        Action<string> message2 = name =>
//        {
//            //Console.WriteLine("Hello "+name);
//        };

//        //message();
//        //message2("Emon");

//        Predicate<int> isEven = x => x % 2 == 0;
//        //Console.WriteLine(isEven(7));


//    }
//}

//Method 1
//public class Program
//{
//    // Delegate ঘোষণা
//    public delegate void MyDelegate(string msg);

//    // একটা মেথড যা delegate ধরতে পারে
//    public static void SayHello(string message)
//    {
//        Console.WriteLine("Hello " + message);
//    }

//    public static void Main()
//    {
//        // Delegate এর অবজেক্ট বানানো
//        MyDelegate del = SayHello;

//        // Delegate এর মাধ্যমে ফাংশন কল
//        del("Assalamualikum\n");
//    }
//}

//Method 2

//public class Program
//{
//    public delegate void PrintDelegate(string text);

//    public static void PrintUpper(string s) => Console.WriteLine(s.ToUpper());
//    public static void PrintLower(string s) => Console.WriteLine(s.ToLower());

//    public static void Main()
//    {
//        PrintDelegate printer = PrintUpper;
//        printer += PrintLower;  // আরও মেথড যোগ করলাম

//        printer("AssalamualikUm");
//    }
//}

//Method 3

//public class Program
//{
//    public delegate int MathDelegate(int a, int b);
//    public static int Add(int x, int y) => x + y;
//    public static int Multiply(int x, int y) => x * y;
//    public static void Main()
//    {
//        MathDelegate del = Add;
//        Console.WriteLine("Add: " + del(5, 3));

//        del = Multiply;
//        Console.WriteLine("Multiply: " + del(5, 3));
//    }
//}

//Method 4

//public class Program
//{
//    public delegate bool CheckDelegate(int number);
//    public static bool IsEven(int n) => n % 2 == 0;
//    public static bool IsPositive(int n) => n > 0;
//    public static void TestNumber(int n, CheckDelegate check)
//    {
//        if (check(n))
//            Console.WriteLine($"{n} is even");
//        else
//            Console.WriteLine($"{n} is negative");
//    }
//    public static void Main()
//    {
//        TestNumber(10, IsEven);
//        TestNumber(-5, IsPositive);
//    }
//}



