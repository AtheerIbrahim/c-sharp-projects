using System;
namespace TemperatureConverter
{
    class Program // (temp * 9/5) + 32 F *** (temp -32 ) * 5/9 C
    {
        static void TempConverter()
        {
             try
            {
                while(true)
                {
                    Console.WriteLine("Enter a temperature and its unit (C or F), or type 'Quit' to exit:");
                    string input = Console.ReadLine() ??"";
                    
                    if (input.ToUpper() == "QUIT")
                    {
                        Console.WriteLine("Program terminated.");
                        break;
                    }
                    
                    string[] result = input.Split(" ");
                    if (result[1].ToUpper() != "C" && result[1].ToUpper() != "F")
                    {
                        Console.WriteLine("Invalid scale. Please enter 'C' for Celsius or 'F' for Fahrenheit.");
                    }
                    else if (!double.TryParse(result[0], out _))
                    {
                        Console.WriteLine("Invalid input. Please enter a numeric temperature.");
                    }
                    else if (result[1].ToUpper() == "C")
                    {
                        Console.WriteLine($"Converted: {result[0]} C = {Math.Round((Convert.ToDouble(result[0]) * 9/5) + 32, 2)} F");
                    }
                    else if (result[1].ToUpper() == "F")
                    {
                        Console.WriteLine($"Converted: {result[0]} F = {Math.Round((Convert.ToDouble(result[0]) - 32 ) * 5/9, 2)} C");
                    }
                }
            }
            catch (Exception ex)
            {
                 Console.WriteLine(ex);
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Temperature Converter App!");
            TempConverter();
        }
    }
}