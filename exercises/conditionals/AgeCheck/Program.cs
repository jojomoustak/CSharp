Console.WriteLine("--- Write an age --- \n");

Console.Write("Age: ");
string readText = Console.ReadLine();

if (int.TryParse(readText, out int age))
{
    string whatAge = age switch
    {
        < 0 => "The age can't be negative",
        <= 12 => "Child",
        < 18 => "Teenager",
        <= 64 => "Adult",
        _ => "Elderly"
     
    }; 

    Console.WriteLine($"Result: {whatAge}");

} else {
    Console.WriteLine("That is not a number");
}

Console.WriteLine("\nEnd of program..");
