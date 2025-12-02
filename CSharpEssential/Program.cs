using CSharpEssential;


int sum = MathHelper.Add(20, 10);
int sub = MathHelper.Subtract(25, 5);

//Console.WriteLine($"Sum : {sum}, Sub : {sub}");

//Console.WriteLine(StringHelper.ToUpperCase("Hello World."));
//Console.WriteLine(StringHelper.Reverse("Hello World."));

string name = "  John Doe  ";
//Console.WriteLine(name.ToUpperCase(true));

TupleExample infos = new TupleExample();
var Info = infos.getInfo();

//Console.WriteLine($"Name: {Info.name}, Age: {Info.age}, Marital Status: {Info.ismarried}");

GenericExample generic = new GenericExample();

var input = generic.Echo<StudentInfo>(new StudentInfo {Name = "Ami Valo", Age = 45});
//Console.WriteLine($"Name: {input.Name}, Age: {input.Age}");

var max = generic.GetMax(100, 200);
var stringMax = generic.GetMax("Apple", "Banana");
//Console.WriteLine($"Number Max: {max}, String Max: {stringMax}\n");

//Box<int> intBox = new Box<int>();
//intBox.Value = 123;
//Box<string> strBox = new Box<string>();
//strBox.Value = "Hello Generics";

Box<StudentInfo> std = new Box<StudentInfo>();

