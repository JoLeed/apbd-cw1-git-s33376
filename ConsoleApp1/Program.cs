using ConsoleApp1.Helpers;

string input = Console.ReadLine() ?? "";
Console.WriteLine(input);
char countedChar = Console.ReadKey().KeyChar;
Console.WriteLine("Ilość znakow: " + input.GetCharsCount(countedChar));