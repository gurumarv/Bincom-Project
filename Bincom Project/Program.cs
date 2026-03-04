//Task 1
Console.WriteLine("Task 1");
String name = "John Doe";
int age = 25;
bool isAdmin = true;
Console.WriteLine($"Name: {name}. \nAge: {age}. \nisAdmin: {isAdmin}");

//Task 2
Console.WriteLine("----------------------------------------");
Console.WriteLine("Task 2");
Console.WriteLine("Enter any whole number:");
int number = Convert.ToInt32(Console.ReadLine());
if (number % 2 == 0)
{
    Console.WriteLine($"The {number} you entered is an even number");
}
else
{
    Console.WriteLine($"The {number} you entered is an odd number");
}

//Task 3
Console.WriteLine("----------------------------------------");
Console.WriteLine("Task 3");
Console.WriteLine("Numbers from 1 to 10:");
for (int i = 1; i <= 10; i++)
{
    Console.WriteLine(i);
}

//Task 4
Console.WriteLine("----------------------------------------");
Console.WriteLine("Task 4");
int[] numberArray = { 2, 4, 6, 8, 10 };
int sum = 0;
foreach (var item in numberArray)
{
    sum += item;
}
Console.WriteLine($"The sum of the numbers in the array is: {sum}");

Console.WriteLine("The numbers in the array are:");
foreach (var item in numberArray)
{
    Console.WriteLine(item);
}


//Task 5
Console.WriteLine("----------------------------------------");
Console.WriteLine("Task 5");
void Greet(string name)
{
    Console.WriteLine($"Hello, {name}!");

}

Greet("Alice");