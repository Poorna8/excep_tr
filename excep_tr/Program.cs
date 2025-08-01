using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace excep_tr
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Steps for handling in c#");
            try
            {
                //Taking two numbers and dividing them

                //This will throw an exception because b is 0
                Console.WriteLine("enter a value");
                int a = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("enter b value");
                int b = Convert.ToInt32(Console.ReadLine());
                int c = a / b;
                int[] arr = new int[5] { 1, 2, 3 };
                Console.WriteLine("Accessing an element outside the bounds of the array:");
                Console.WriteLine("--");
            }
            catch (DivideByZeroException ex)
            {
                // Catching the exception and printing the message
                Console.WriteLine("Exception caught: " + ex.Message);

                throw; // Rethrowing the exception

            }
            catch(Exception ex)
            {
                // Catching any other exception and printing the message
                Console.WriteLine("Exception caught: " + ex.Message);
            }
            catch(ArrayIndexOutofBoundsException ex)
            {
                // Catching ArrayIndexOutOfBoundsException specifically
                Console.WriteLine("Array Index Out of Bounds Exception caught: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("This block always executes.");
                Console.WriteLine("press any key to exit");
                //Console.ReadKey();
            }
        }
    }
}
