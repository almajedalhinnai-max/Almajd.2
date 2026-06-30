using System;

using System.Globalization;

// 1. Ask for the Car Name (String)

Console.Write("Please Enter Car Name: ");

string carName = Console.ReadLine();

// 2. Ask for the Top Speed (Integer)

Console.Write("Please Enter Top Speed (km/h): ");

int topSpeed = int.Parse(Console.ReadLine());

// 3. Ask for the Car Price (Float) - CultureInfo ensures it accepts decimal points smoothly

Console.Write("Please Enter Car Price ($): ");

float carPrice = float.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

Console.WriteLine("-----------------------------------------");

// 4. Printing the entered data

Console.WriteLine("Car Name: " + carName);

Console.WriteLine("Top Speed: " + topSpeed + " km/h");

Console.WriteLine("Car Price: $" + carPrice);

// 5. The Boolean Comparison (bool)

// The computer checks: Is the car price less than $25,000?

bool isBudgetCar = carPrice < 25000;

// 6. Printing the logical result (Will print True or False)

Console.WriteLine("Is this car budget-friendly? " + isBudgetCar);

// Wait for a key press before closing the console screen

Console.ReadKey();

