namespace DoWhileLoopTasks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //9.Repeat a prompt until the user enters 'N' using a do-while loop.
            Console.WriteLine("Enter text: ");
            string text = Console.ReadLine();

            do
            {
                Console.WriteLine("Enter text: ");
            }
            while ((text = Console.ReadLine()) != "N");
            Console.WriteLine("Goodbye!");
        }
    }
}
