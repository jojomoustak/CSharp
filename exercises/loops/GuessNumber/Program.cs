Console.WriteLine("--- Guess the Number Game ---\n");

int correctNumber = Random.Shared.Next(1,101);

int number = 0;
int tries = 0;

while(number != correctNumber)
{
    Console.Write("Integer Number: ");
    string readText = Console.ReadLine();

    if (int.TryParse(readText, out number))
    {
        if (number < correctNumber)
        {
            Console.WriteLine("Guess higher!\n");
        } else if (number > correctNumber)
        {
            Console.WriteLine("Guess Lower!\n");
        }

        tries++;
    } else {
        Console.WriteLine("That is not an integer number");
    }
}

Console.WriteLine($"\nCongrats! You found the number: {correctNumber} in {tries} tries!");
Console.WriteLine("\nEnd of program...");

