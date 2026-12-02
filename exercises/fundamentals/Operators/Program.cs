Console.Write("--- Write two integer numbers ---\n\n");

Console.Write("First number: ");
string readText1 = Console.ReadLine();
Console.Write("Second number: ");
string readText2 = Console.ReadLine();

int number1 = int.Parse(readText1);
int number2 = int.Parse(readText2);

int sum = number1 + number2;
int sub = number1 - number2;
int multiply = number1 * number2;
double division = (double)number1 / number2;
int modulo = number1 % number2;

Console.WriteLine($"\nThe summary of the two integer numbers is: {sum}");
Console.WriteLine($"The subtraction of the two integer numbers is: {sub}");
Console.WriteLine($"The multiplication of the two integer numbers is: {multiply}");
Console.WriteLine($"The division of the two integer numbers is: {division}");
Console.WriteLine($"The modulo of the two integer numbers is: {modulo}");

Console.Write("\nEnd of program...");