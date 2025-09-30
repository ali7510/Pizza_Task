using System.Xml.Schema;

namespace TaskSolution
{
    enum Food
    {
        Pizza = 1,
        pizza = 1,
        Burger = 2,
        burger = 2,
        Salad = 3,
        salad = 3
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            bool isParsed = false;
            Object food = null;

            Console.Write("Enter your favorite food: ");
            isParsed = Enum.TryParse(typeof(Food), Console.ReadLine(), out food);

            if (isParsed)
            {
                Console.WriteLine($"You chose: {food}");
            }
            else
            {
                Console.WriteLine("That food is not on the menu");
            }
        }
    }
}
