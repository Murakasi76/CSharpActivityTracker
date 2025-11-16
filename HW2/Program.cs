namespace HW2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Activity monday = new Activity("Monday", 12500);
            Activity tuesday = new Activity("Tuesday", 4500);
            Activity wednesday = new Activity("Wednesday", 8500);

            Console.WriteLine(monday.PrintInfo());
            Console.WriteLine(tuesday.PrintInfo());
            Console.WriteLine(wednesday.PrintInfo());
        }
    }
}
