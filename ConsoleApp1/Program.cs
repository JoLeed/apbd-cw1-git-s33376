using ConsoleApp1.Helpers;

string input = Console.ReadLine() ?? "";
Console.WriteLine(input);
char countedChar = Console.ReadKey().KeyChar;
Console.WriteLine("Ilość znakow: " + input.GetCharsCount(countedChar));


Console.WriteLine("Średnia z liczb 1,2,3,4: " + StatisticsHelper.CalculateAverage([1,2,3,4]));
Console.ReadKey();