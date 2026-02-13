using System;

int w = 10;
float d = 5.75f;

Console.WriteLine("Original Values:");
Console.WriteLine($"Integer w = {w}");
Console.WriteLine($"Float d = {d}");

// Automatic Conversion (int → float)
float autoValue = w;
Console.WriteLine("\nAfter Automatic Conversion:");
Console.WriteLine($"autoValue = {autoValue}");

// Forced Conversion (float → int)
int forcedValue = (int)d;
Console.WriteLine("\nAfter Forced Conversion:");
Console.WriteLine($"forcedValue = {forcedValue}");

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();