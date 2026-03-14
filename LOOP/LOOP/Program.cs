using System;

namespace LOOP
{
    class Loop
    {
        static void Main()
        {
            // for loop
            //for (int i = 0; i < 10; i++)
            //{
            //    Console.SetCursorPosition(10, 10);
            //    Console.Write("Hello World");
            //}



            // while loop
            A:
            int i = 3;
            
            while (i >= 1)
            {
                
                Console.Write("Enter Your Name: "); string? name = Console.ReadLine();
                if(name == "ha")
                {
                    Console.WriteLine("Welcome");
                }
                else
                {
                    i--;
                    if(i>0)
                    {
                        Console.WriteLine("Please be careful you have " + i +" times left to input");
                        Console.ReadKey();
                        Console.Clear();
                    }
                    else
                    {
                        for(int j = 10; j >= 1; j--)
                        {
                            Console.SetCursorPosition(0,5); Console.Write("Please wait "+ j + "s to input again");Thread.Sleep(100);
                        }
                        Console.Clear();
                        goto A;
                       
                    }
                }
            }

        }
    }
}