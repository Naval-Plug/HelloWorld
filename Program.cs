namespace HelloWorld
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ask for name and input prompt

            Console.WriteLine("What is your name soldier?");
            //store names and ska for last name
            string firstName = Console.ReadLine();
            Console.WriteLine("And your last name?");
            string lastName = Console.ReadLine();
            //asks for alligence
            Console.WriteLine(firstName + " "+ lastName + ", do you serve the God-Emperor of Mankind? Yes or no for simplicity please.");
            string answerQ = Console.ReadLine();
            // resule of yes, no or else answer to answerQ
            if (answerQ == "yes")
            {
                Console.WriteLine("The go serve your purpose and die for your Imperium gaurdsman.");
            }
            else if (answerQ == "no")
            {
                Console.WriteLine("I have no use for a soldier without faith, I will have you sevitored.");
            }
            else
            {
                Console.WriteLine("If you won't answer my question correctly then i will have you servitored.");
            }
        }
    }
}
