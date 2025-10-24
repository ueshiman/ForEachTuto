// See https://aka.ms/new-console-template for more information
using ForEachTuto;

Console.WriteLine("Hello, World!");

var v = new NoEnumerable();

foreach (var i in v)
{
    Console.WriteLine($"valu = {i}");
}

// v.Select();