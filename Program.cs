using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act.List4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> birthYears = new List<string>();
                List<int> validYears = new List<int>();
                int currentYear = DateTime.Now.Year;

                Console.WriteLine("Enter 5 birth years:");

                while (validYears.Count < 5)
                {
                    Console.Write($"Birth year {validYears.Count + 1}: ");
                    string input = Console.ReadLine();

                    if (int.TryParse(input, out int year))
                    {
                        birthYears.Add(input);
                        validYears.Add(year);
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter a numeric year.");
                    }
                }

                Console.WriteLine("\n Age and Classification");
                for (int i = 0; i < validYears.Count; i++)
                {
                    int age = currentYear - validYears[i];
                    string classification;

                    if (age < 18)
                        classification = "Minor";
                    else if (age < 60)
                        classification = "Adult";
                    else
                        classification = "Senior";

                    Console.WriteLine($"Birth Year: {validYears[i]} → Age: {age} → {classification}");
                }
            
        }

    }
}

