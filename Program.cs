// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
Console.WriteLine("This is Evan's tricky console app!");

Console.Write("Enter your first word: ");
string firstWord = Console.ReadLine();

Console.Write("Enter your second word: ");
string secondWord = Console.ReadLine();

char[] reversedFirst = firstWord.ToCharArray();
Array.Reverse(reversedFirst);

char[] reversedSecond = secondWord.ToCharArray();
Array.Reverse(reversedSecond);

Console.WriteLine($"\nBackwards, those are: {new string(reversedFirst)} {new string(reversedSecond)}");

Console.WriteLine("\nPress Enter to exit...");
Console.ReadLine(); // Keeps the console open until user presses Enter
