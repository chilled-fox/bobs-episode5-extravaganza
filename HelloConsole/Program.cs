using System;
using HelloConsoleBanner;
using SharedUtilities;

namespace HelloConsoleProgram

{
    public static class HCProgram
    {
        public static void Main(string[] args)
        {
            
            Console.WriteLine("What would you like to do?");
            Console.WriteLine("Option 1 - Say Hello? \nOption 2 - See a pithy remark.");
            string checkOptions = Console.ReadLine();

            if (checkOptions == "1")
                {
                    HCBanner.PrintBannerFirst();
                    Console.WriteLine("Do you want to go again? Yes or No");
                    string answer = Console.ReadLine();
                    if (answer == "Yes")
                        {   
                            HCBanner.PrintBannerLast();
                        }
                    else if (answer == "No")
                        {
                            Console.WriteLine("Goodbye!");
                        }   
                }
            else if (checkOptions == "2")
                {
                    global: UtilityConsoleProgram.UtilityConsole.UtilityConsoleQuestions();;
                }

        }
            
    }

}
