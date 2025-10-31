// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
Console.WriteLine("This is Evan's tricky console app!");

Console.Write("Enter a Single word here: ");
string input = Console.ReadLine();

char[] reversed = input.ToCharArray();
Array.Reverse(reversed);

Console.WriteLine($"Backwards, that's: {new string(reversed)}");

Console.WriteLine("\nPress Enter to exit...");
Console.ReadLine(); // Keeps the console open until user presses Enter