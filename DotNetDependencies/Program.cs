// See https://aka.ms/new-console-template for more information
using Humanizer;

// Humanizer examples
Console.WriteLine("Humanizer Package Demo");
Console.WriteLine("----------------------");

// Pluralize words
Console.WriteLine("pizza".Pluralize());
Console.WriteLine("person".Pluralize());

// Ordinalize numbers
Console.WriteLine(1.Ordinalize());
Console.WriteLine(2.Ordinalize());
Console.WriteLine(3.Ordinalize());

// Humanize dates
Console.WriteLine(DateTime.UtcNow.AddHours(-2).Humanize());
Console.WriteLine(DateTime.UtcNow.AddDays(-1).Humanize());

// Humanize strings
Console.WriteLine("PascalCaseString".Humanize());