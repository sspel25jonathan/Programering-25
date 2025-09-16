using System.Formats.Asn1;

namespace uppgift3
{
    public class uppgift3
    {
        static void Main(string[] args)
        {

            double ans = 0;
            Console.WriteLine("hey welcome to easy mini. Plases enter your first value");

            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Write the second number");

            double num2 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Addition[1], Subtract[2], Division[3], Multiplication[4] ");

            int choice = Convert.ToInt16(Console.ReadLine());

            if (choice == 1)
            {
                ans = num1 + num2;
                Console.WriteLine("Answer = " + ans);
            }
            else if (choice == 2)
            {
                ans = num1 - num2;
                Console.WriteLine("Answer = " + ans);
            }
            else if (choice == 3)
            {
                ans = num1 / num2;
                Console.WriteLine("Answer = " + ans);
            }
            else if (choice == 4)
            {
                ans = num1 * num2;
                Console.WriteLine("Answer = " + ans);
            }
            else
            {
                Console.WriteLine("You pick a choice that you coudnt, relaunch the program.");
            }
        }
    }
}