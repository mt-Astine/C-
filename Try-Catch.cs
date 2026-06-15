class Program
{
    static void Main(String[] args)
    {
        Console.WriteLine("Enter a number:");
        string input = Console.ReadLine();

        Console.WriteLine("Enter another number:");
        string input2 = Console.ReadLine();

        try
        {
            int num1 = Convert.ToInt32(input);
            int num2 = Convert.ToInt32(input2);

            int result = Divide(num1, num2);
            Console.WriteLine($"The result of {input} divided by {input2} is: {result}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Please enter valid numbers.");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Cannot divide by zero.");
        }
        catch (OverflowException)
        {
            Console.WriteLine("The number entered is too large or too small.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An unexpected error occurred: {ex.Message}");
        }

        Console.WriteLine("Press any key to exit.");
        Console.ReadKey();
        
        static int Divide(int a, int b)
        {
            return a / b;
        }

    }
}