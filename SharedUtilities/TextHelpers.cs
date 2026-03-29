namespace SharedUtilities
{
    public static class NameQuestions
    {
        public static string FirstNameQ()
        {
            Console.WriteLine("What is your first name?");
            string firstName = Console.ReadLine();
            Console.WriteLine($"Hello {firstName}");
            return firstName;
        }

        public static string LastNameQ()
        {
            Console.WriteLine("What is your first name?");
            string lastName = Console.ReadLine();
            Console.WriteLine($"Hello there {lastName}");
            return lastName;
        }


        public static class TextHelpers
{
            public static string MakeTitle(string text)
            {
                return $"*** {text.ToUpper()} ***";
            }
}


    }

}