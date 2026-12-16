using System;
using System.Collections.Generic;
using System.Text;

namespace Leason2
{
    internal class GUIConsole : Leason1.MMath
    {
        public void GUIRun()
        {
            while (true) { 
                Console.WriteLine("Select the desired method:");
                Console.WriteLine("[1] Method: [Factorial]");
                Console.WriteLine("[2] Method: [Max]");
                Console.WriteLine("[3] Method: [Min]");
                Console.WriteLine("[4] Method: [Sum]");
                Console.WriteLine("XXXXXXXXXXXXXXXXX");
                Console.WriteLine("[5] Clear console: [Clean]");
                Console.WriteLine("[6] Finish work: [EXIT]");

                string userChoice = Console.ReadLine().ToLower();

                bool answer = false;

                int Num = 0;
                string input = "";
                double[] arrNum;
                switch (userChoice)
                {
                    
                    case "factorial" or "1":
                        Console.Write("[FAC] Enter a single number for which you want to calculate the factorial: ");
                        Num = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Answer: {0}", Factorial(Num));

                        break;
                    case "max" or "2":
                        Console.Write("[MAX] Enter an array of characters, separated by spaces: ");
                        input = Console.ReadLine() ?? "";
                        arrNum = input
                            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                            .Select(double.Parse)
                            .ToArray();

                        Console.WriteLine("Answer: {0}", Max(arrNum));

                        break;
                    case "min" or "3":
                        Console.Write("[MIN] Enter an array of characters, separated by spaces: ");
                        input = Console.ReadLine() ?? "";
                        arrNum = input
                            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                            .Select(double.Parse)

                            .ToArray(); 
                        
                        Console.WriteLine("Answer: {0}", Min(arrNum));

                        break;
                    case "sum" or "4":
                        Console.Write("[SUM] Enter an array of characters, separated by spaces: ");
                        input = Console.ReadLine() ?? "";
                        arrNum = input
                            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                            .Select(double.Parse)
                            .ToArray();

                        Console.WriteLine("Answer: {0}", Sum(arrNum));

                        break;
                    case "clean" or "5":
                        Console.Clear();
                        break;
                    case "exit" or "6":
                        answer = true;
                        break;
                    default:
                        Console.WriteLine("Error Method. Please try again");
                        break;
                }

                if (answer) break;
                else Console.WriteLine();
            }

            
        }
    }
}
