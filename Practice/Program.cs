using Practice.SecondTask;
using Practice.FirstTask;

Console.WriteLine("Первое задание:");

var firstTask = new FirstTask();
Console.WriteLine(firstTask.CalculateInterest(1000, 5, 10));

Console.WriteLine("Второе задание:");

var secondTask = new SecondTask();
Console.WriteLine(secondTask.DrawingRhombus(7));