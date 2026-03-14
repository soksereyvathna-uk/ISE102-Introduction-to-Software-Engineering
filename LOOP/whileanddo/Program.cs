using System;
namespace TESTLG
{
    class Test
    {
        static void Main()
        {
            
            do
            {
                Console.Write("Enter username: "); string? username = Console.ReadLine();
                Console.Write("Enter Age: "); double age = Convert.ToDouble(Console.ReadLine());
                if (age == 9.0)
                {
                    Console.WriteLine("Welcome");
                    break;
                }
                else
                {
                    Console.WriteLine("Pres any");
                }

            } while (true);
        }
    }
}