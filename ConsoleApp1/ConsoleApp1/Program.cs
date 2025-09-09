namespace ConsoleApp1
{
    internal class Program
    {
        static double AddFunction(double x, double y) {
            return x + y;
        
        }
        static double SubFunction(double x, double y)
        {
             return x-y;

        }
        static double MultiFunction(double x, double y)
        {
            return x * y;

        }
        static double DivtiFunction(double x, double y)
        {
            return x / y;

        }
        static void exitFunction()
        {
            return ;

        }
        static void Main(string[] args)
        {
            Console.WriteLine("Please enter any charchter from list");
            char C = 'g';
            double x = 0; double y = 0; double R = 0;
            do
            {
                Console.WriteLine("a- Add ");
                Console.WriteLine("b Subtract");
                Console.WriteLine("c- multi");
                Console.WriteLine("d- div");
                Console.WriteLine("e-exit");
                C = char.Parse(Console.ReadLine());
                if (C == 'e' | C == 'E')
                {
                    exitFunction();
                    break;

                }
                Console.WriteLine("Enter value of number one");
                x = double.Parse(Console.ReadLine());
            
                Console.WriteLine("Enter value of number two");
                y = double.Parse(Console.ReadLine());
                if (C == 'A' | C == 'a')
                {
                   
                    R = AddFunction(x, y);

                    Console.WriteLine($"Addetion is {R}");

                }
                else if (C == 'b' | C == 'B')
                {

                    R = SubFunction(x, y);

                    Console.WriteLine($"Subtraction is {R}");

                }
                else if (C == 'c' | C == 'C')
                {

                    R = MultiFunction(x, y);

                    Console.WriteLine($"Multiblication is {R}");

                }
                else if (C == 'd' | C == 'D')
                {

                    R = DivtiFunction(x, y);

                    Console.WriteLine($"Devision is {R}");

                }
             
            }
            while (C!='e');
            
            
        
          
        }
    }
}
