/// <summary>
/// Write a program and ask the user to continuously enter a number or type "Quit" to exit. The list of numbers may 
/// include duplicates. Display the unique numbers that the user has entered.
/// </summary>


using System.Globalization;

namespace C_sharp_course_Arrays_and_Lists_ex4
{
    class Program
    {
        static void Main(string[] args)
        {

            var numbers = new List<int>();

            while (true)
            {

                Console.Write("Type a number or type 'quit'to exit: ");
                var number = Console.ReadLine();
                
                if (number != "quit")
                {
                    numbers.Add(Convert.ToInt32(number));
                   
                }
                else
                {
                    break;
                }
                
            }
            var uniques = new List<int>();
            foreach (var number in numbers)
            {
                if (!uniques.Contains(number))
                {
                    uniques.Add(number);
                }
             
            }
            Console.WriteLine("Unique numbers: ");
            foreach (var number in uniques)
            {
                Console.WriteLine(number);

            }
            


        }       
    }
}
