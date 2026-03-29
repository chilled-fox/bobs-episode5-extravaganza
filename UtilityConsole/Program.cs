using UtilityConsoleBanner;
using System;

namespace UtilityConsoleProgram
{
    public static class UtilityConsole
    {
        public static void UtilityConsoleQuestions()
        {
            UCBanner.UCPrintBanner();

            Console.WriteLine("UtilityConsole is running...");
            Console.WriteLine("Press Enter to return to HelloConsole.");
            Console.ReadLine();

        }
    }

}