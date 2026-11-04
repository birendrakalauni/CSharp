using System;
namespace AdvancedFeatures
{
    class ExceptionHandlingExample
    {
        public static void Run()
        {
            try
            {
                int i =20;
                int j =0;
                double result = i/j;

                object obj = default(int);
                int i2 = (int)obj;

                Console.WriteLine($"Result: {result}");
                Console.WriteLine($"Value: {i2}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Attempted divide by zero. {ex.Message}");
            }
            catch (InvalidCastException ex)
            {
                Console.WriteLine($"Invalid casting. {ex.Message}");
            }
            catch (StackOverflowException ex)
            {
                Console.WriteLine($"Stack overflow. {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred. {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Exception handling completed!");
            }
        }
    }
}