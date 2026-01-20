
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MillimetreConverter
{
    class Program
    {
        static void Main(string[] args)
        {

            //Prompt the user to enter a value in millimeters
            Console.WriteLine("Welcome to the Millimetre Converter! ");
            Console.Write("Enter the total millimetres: ");

            try
            {
                string sMilli = Console.ReadLine();

                //Convert input from string to integer
                int iMilli = int.Parse(sMilli);

                //Convert the value to kilometers
                int iKilo = (iMilli / 1000000);
                int iKilometres = iMilli % 1000000; //Calculate the remainder in millmetres

                //Calculate the value of the previous remainder in metres
                int iMetre = (iKilometres / 100);
                int iMetres = iKilometres % 100; //Calculate the remainder in millimetres

                //Calculate the value of the previous remainder in centimetres
                int iCentimetres = (iMetres / 10);
                int iCMs = iMetres % 10; //Calculate the remainder in millimetres

                int iMillimetres = iCMs; //The value is already in millimeters so make them equal

                Console.WriteLine(iMilli + "is equal to: "); //Present the output in a neat manner
                Console.WriteLine(iKilo + "km, " + iMetre + "m, " + iCentimetres + "cm, and " + iMillimetres + "mm.");



                Console.WriteLine("Press any key to exit...");

            }
            catch (FormatException) //Prevent user from inputing values that aren't integers
            {
                Console.WriteLine("Please enter a NUMBER only!");
            }
            Console.ReadKey(); //Keep the console open until user closes it
        }
    }
}