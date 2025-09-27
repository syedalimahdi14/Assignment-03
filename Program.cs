// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main()
    {
        string lastChoice = "";
        while (true)
        {
            // Step 1: Menu
            Console.WriteLine("\n--- Unit Converter Pro ---");
            Console.WriteLine("1. Kilometers to Miles");
            Console.WriteLine("2. Kilograms to Pounds");
            Console.WriteLine("3. Celsius to Fahrenheit");
            Console.WriteLine("4. Meters to Feet");
            Console.WriteLine("5. Exit");

            if (!string.IsNullOrEmpty(lastChoice))
            {
                Console.WriteLine($"[Enter] to repeat last choice ({lastChoice})");
            }

            Console.Write("Choose an option: ");
            string choice = Console.ReadLine()?.Trim();

            // Step 2: Handle Enter → repeat last choice
            if (string.IsNullOrEmpty(choice) && !string.IsNullOrEmpty(lastChoice))
            {
                choice = lastChoice;
            }

            // Step 3: Exit option
            if (choice == "5")
            {
                Console.WriteLine("Exiting... Goodbye!");
                break;
            }

            // Step 4: Perform chosen conversion
            switch (choice)
            {
                case "1": // km → mi
                    double km = ReadDouble("Enter kilometers: ");
                    double miles = km * 0.621371;
                    Console.WriteLine($"{km:F2} km = {miles:F2} miles");
                    lastChoice = "1";
                    break;

                case "2": // kg → lb
                    double kg = ReadDouble("Enter kilograms: ");
                    double lbs = kg * 2.20462;
                    Console.WriteLine($"{kg:F2} kg = {lbs:F2} lbs");
                    lastChoice = "2";
                    break;

                case "3": // °C → °F
                    double celsius = ReadDouble("Enter Celsius: ");
                    double fahrenheit = (celsius * 9 / 5) + 32;
                    Console.WriteLine($"{celsius:F2} °C = {fahrenheit:F2} °F");
                    lastChoice = "3";
                    break;

                case "4": // m → ft
                    double meters = ReadDouble("Enter meters: ");
                    double feet = meters * 3.28084;
                    Console.WriteLine($"{meters:F2} m = {feet:F2} ft");
                    lastChoice = "4";
                    break;

                default:
                    Console.WriteLine("Invalid choice! Please try again.");
                    break;
            }
        }
    }

    // Helper: safely read double values
    static double ReadDouble(string prompt)
    {
        double value;
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine()?.Trim();

            if (double.TryParse(input, out value))
                return value;

            Console.WriteLine("Invalid number, try again!");
        }
    }
}

