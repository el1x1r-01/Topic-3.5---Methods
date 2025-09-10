using System.Security.Cryptography.X509Certificates;

namespace Topic_3._5___Methods
{
    internal class Program
    {
        public static void DrawCheck()
        {
            Console.WriteLine("     /");
            Console.WriteLine("    /");
            Console.WriteLine("\\  /");
            Console.WriteLine(" \\/");
        }

        public static void DrawX()
        {
            Console.WriteLine("\\    /");
            Console.WriteLine(" \\  /");
            Console.WriteLine("  \\/");
            Console.WriteLine("  /\\");
            Console.WriteLine(" /  \\");
            Console.WriteLine("/    \\");
        }

        public static double CalculateTax(double price)
        {
            const double taxRate = 0.13;
            return price * taxRate;
        }

        public static double Square(double number)
        {
            return 8 * 8;
        }

        public static void drawSquare()
        {
            Console.WriteLine(" __ ");
            Console.WriteLine("|  |");
            Console.WriteLine("|__|");
        }

        public static double FinalPrice(double price)
        {
            const double taxRate = 0.13;
            return price + (price * taxRate);
        }

        public static double CircleCircumference(double radius)
        {
            double radius = 7;
            return 2 * Math.PI * radius;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Hello, world!");
            DrawCheck();

            Console.WriteLine("");

            DrawCheck();
            DrawCheck();
            DrawCheck();
            DrawCheck();

            Console.WriteLine("");

            DrawX();

            Console.WriteLine("");

            double itemPrice = 100;
            double tax = CalculateTax(itemPrice);
            Console.WriteLine("Tax is: $" + tax);

            Console.WriteLine("");

            drawSquare();

            Console.WriteLine("");

            double final = FinalPrice(itemPrice);
            Console.WriteLine("The final price is: $" + final);

            //Supposed to be FinalPrice(double price)

            double radius = 7;
            Console.WriteLine("The circumference of a cirle with a radius of " + radius + " is " + CircleCircumference);
        }
    }
}
