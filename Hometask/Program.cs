using System;
using Hometask;


SmartPhone phone = new SmartPhone(8, 128, "Touch", 0);

phone.TakeSelfie();
phone.TakeSelfie();

Console.WriteLine($"RAM: {phone.Ram} GB");
Console.WriteLine($"Storage: {phone.Storage} GB");
Console.WriteLine($"Keyboard: {phone.Keyboard}");
Console.WriteLine($"Selfies: {phone.NumberOfSelfies}");

phone.AddRam(4);
phone.AddStorage(64);

Console.WriteLine($"RAM: {phone.Ram} GB");
Console.WriteLine($"Storage: {phone.Storage} GB");

Laptop laptop = new Laptop(16, 512, "Physical", 2.5);
Console.WriteLine($"RAM: {laptop.Ram} GB");
Console.WriteLine($"Storage: {laptop.Storage} GB");
Console.WriteLine($"Keyboard: {laptop.Keyboard}");
Console.WriteLine(laptop.GetWeight());

laptop.AddRam(8);
laptop.AddStorage(256);

Console.WriteLine($"RAM: {laptop.Ram} GB");
Console.WriteLine($"Storage: {laptop.Storage} GB");
