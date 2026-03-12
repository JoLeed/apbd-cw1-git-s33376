using ConsoleApp1.Helpers;

string input = Console.ReadLine() ?? "";
Console.WriteLine(input);
char countedChar = Console.ReadKey().KeyChar;
Console.WriteLine();
Console.WriteLine("Ilość znakow: " + input.GetCharsCount(countedChar));

Console.WriteLine("Średnia z liczb 1,2,3,4,5: " + StatisticsHelper.CalculateAverage([1,2,3,4,5])); // Use case

Console.WriteLine("Min z liczb 1,2,3,4,5,7: " + StatisticsHelper.CalculateMin([1, 2, 3, 4, 5, 7])); // Use case
Console.ReadKey();
// Hello there