using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpDecisionStatements
{
    internal class Program
    {
        static void Main(string[] args)
        {

            {
                try
                {
                    if_Statement();         //Question:1. if
                    ifelse_Statement();     //Question:2. if else
                    Cascading_if();         //Question:3.  if else if
                    NestedifStatements();   //Question:4. Nested if
                    switch_Statement();     //Question:5. switch




                }
                catch (Exception ex)
                {

                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    Console.ReadLine();
                }
            }
        }

            private static void switch_Statement()
            {
                string course = "C#";
                switch (course)
                {
                    case "C#":
                        Console.WriteLine("Enter into Lab2.");
                        break;
                    case "AutoCAD":
                        Console.WriteLine("Enter into Lab1.");
                        break;
                    default:
                        Console.WriteLine("Enter into Lab3.");
                        break;
                }
            }

            private static void NestedifStatements()
            {
                int giveInput = 1;
                for (int i = 0; i <= giveInput; i++)
                {
                    Console.WriteLine("Enter your earned marks");
                    int earnedMark = Convert.ToInt16(Console.ReadLine());

                    if (earnedMark >= 0 && earnedMark <= 100)
                    {
                        if (earnedMark >= 80 && earnedMark <= 100)
                        {
                            Console.WriteLine("You have got A");
                        }
                        else if (earnedMark >= 70 && earnedMark < 80)
                        {
                            Console.WriteLine("You have got B");
                        }
                        else if (earnedMark >= 60 && earnedMark < 70)
                        {
                            Console.WriteLine("You have got C");
                        }
                        else if (earnedMark >= 50 && earnedMark < 60)
                        {
                            Console.WriteLine("You have got D");
                        }
                        else
                        {
                            Console.WriteLine("You have got F. That means you've failed.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid Number");
                    }
                    Console.WriteLine();
                }
            }

            private static void Cascading_if()
            {
                {
                    int money = 480;
                    if (money >= 500)
                    {
                        Console.WriteLine("You can buy a phone and Laptop");

                    }
                    else if (money >= 150)
                    {
                        Console.WriteLine("You can buy a phone");
                    }
                    else
                    {
                        Console.WriteLine("You can buy watch");
                    }
                }
            }
        private static void ifelse_Statement()
        {
            int money = 100;
            if (money >= 200)
            {
                Console.WriteLine("You can buy a Burger and Pizza");

            }
            else
            {
                Console.WriteLine("You can only buy a Burger");
            }
        
            }

            private static void if_Statement()
            {
                int age = 18;

                if (age >= 18)
                {
                    Console.WriteLine("You are an adult");
                }
            }
        
    }
}
    

