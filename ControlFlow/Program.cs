using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlFlow
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 20; int y = 25;
            // if then 
            if (x > y) {
                Console.WriteLine("X is greater than Y");
            }

            //if else

            if (x < y)
            {

                Console.WriteLine("X is greater than Y");

            }
            else {
                Console.WriteLine("X isn't greater than Y");
            }

            //if else if

            if (x > 10 && y < 30)
            {
                Console.WriteLine("Yes x is greater than 10 and y is less than 30");

            }
            else if (x == 20 && y == 25) {

                Console.WriteLine("Y is equal to 20 and X is equal to 25");

            }
            else{

                Console.WriteLine("all above is wrong ");
             }

            //switch statement

            char UserInput;
            Console.WriteLine("Enter a charachter to check if it vowel");
            UserInput = Convert.ToChar(Console.ReadLine());

            switch (char.ToLower(UserInput)) {

                case 'a':
                    Console.WriteLine("VOWEL");
                    break;
                case 'e':
                    Console.WriteLine("VOWEL");
                    break;
                case 'i':
                    Console.WriteLine("VOWEL");
                    break;
                case 'o':
                    Console.WriteLine("VOWEL");
                    break;
                 case 'u':
                    Console.WriteLine("VOWEL");
                    break;
                default:
                    Console.WriteLine("Not a VOWEL");
                    break;

            }
            // Grouped cases
            char Charater;
            Console.WriteLine("Enter a charachter to check if it Carlos");
            Charater = Convert.ToChar(Console.ReadLine());

            switch (char.ToLower(Charater))
            {

                case 'c':                 
                case 'a':
                case 'r':
                case 'l':
                case 'o':
                case 's':
                    Console.WriteLine("its exist the name");
                    break;

                default:
                    Console.WriteLine("dosn't exist");
                    break;

            }

            //simple calculator

            char Operation;
            double First, Second, Result;
            Console.WriteLine("Enter the First Number: ");
            First = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter the Second Number: ");
            Second = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter The Operation: (+ - / *)");
            Operation = Convert.ToChar(Console.ReadLine());

            switch (Operation) {

                case '+':
                    Result = First + Second; 
                    Console.WriteLine("{0} + {1} = {2}", First,Second, Result );
                    break;
                case '-':
                    Result = Second - First;
                    Console.WriteLine("{0} - {1} = {2}", First, Second, Result);
                    break;
                case '*':
                    Result = First * Second;
                    Console.WriteLine("{0} * {1} = {2}", First, Second, Result);
                    break ;
                case '/':
                    Result = First / Second;
                    Console.WriteLine("{0} / {1} = {2}", First, Second, Result);
                    break ;
                default:
                    Console.WriteLine("Error, Invalid operator ");
                    break;
            }

            // comparing string

            string Name;
            Console.WriteLine("Enter a name: ");
            Name = Console.ReadLine();
            switch (Name.ToLower())
            {

                case "Carlos":
                    Console.WriteLine("Carlos is a family member");
                    break;
                case "Ricardo":

                    Console.WriteLine("Ricardo is Carlos uncle");
                    break;
                case "Karla":

                    Console.WriteLine("Karla is Ricardo fiance");
                    break;
                default:
                    Console.WriteLine("It's not a family member name ");
                    break;
            }

            Console.ReadKey();  
        }
    }
}
